using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.GlobalSettingsDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class EntityConfigurationException : Exception
    {
        public EntityConfigurationException(string message) : base(message) { }
        public EntityConfigurationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class EntityConfigurationRepository : IEntityConfigurationRepository
    {
        private readonly ApplicationDbContext _context;

        public EntityConfigurationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EntityConfiguration>> GetAllAsync()
        {
            return await _context.EntityConfigurations.ToListAsync();
        }

        public async Task<EntityConfiguration?> GetByIdAsync(int id)
        {
            return await _context.EntityConfigurations.FindAsync(id);
        }

        public async Task<EntityConfiguration?> GetByEntityTypeAsync(EntityTypeEnum entityType)
        {
            return await _context.EntityConfigurations
                .FirstOrDefaultAsync(e => e.EntityType == entityType);
        }

        public async Task<EntityConfiguration> CreateAsync(EntityConfiguration entity)
        {
            _context.EntityConfigurations.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<EntityConfiguration> UpdateAsync(EntityConfiguration entity)
        {
            _context.EntityConfigurations.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(EntityConfiguration entity)
        {
            _context.EntityConfigurations.Remove(entity);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Generates a unique code for the specified entity type with concurrency protection.
        /// Uses database row-level locking (UPDLOCK, HOLDLOCK) to prevent duplicate codes 
        /// when multiple entities are created simultaneously. Implements retry logic to handle 
        /// transient database conflicts with exponential backoff.
        /// Auto-creates default configurations for Employee (EMP-1000) and Student (STU-1000) if not configured.
        /// Thread-safe and handles high-concurrency scenarios.
        /// </summary>
        /// <param name="entityType">The type of entity to generate code for (Employee, Student, etc.)</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>Tuple containing the prefix and the generated number (padded with zeros)</returns>
        /// <exception cref="EntityConfigurationException">Thrown when entity configuration is not found or max retries exceeded</exception>
        public async Task<(string Prefix, string Number)> GenerateCodeAsync(EntityTypeEnum entityType, CancellationToken cancellationToken = default)
        {
            const int maxRetries = 5;
            const int baseDelayMilliseconds = 50;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                // FIXED: Check if a transaction already exists on this DbContext
                // This prevents "connection is already in a transaction" error when called
                // from within another transaction (e.g., AddUserAsync)
                IDbContextTransaction? transaction = null;
                bool hasExistingTransaction = _context.Database.CurrentTransaction != null;

                if (!hasExistingTransaction)
                {
                    // Only create a new transaction if one doesn't already exist
                    // Use Serializable isolation level to prevent phantom reads and ensure consistency
                    transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
                }

                try
                {
                    // SQL Server row-level locking with UPDLOCK and HOLDLOCK
                    // UPDLOCK: Prevents other transactions from acquiring update locks
                    // HOLDLOCK: Holds the lock until transaction completes
                    // This prevents two concurrent transactions from reading the same StartNumber
                    var config = await _context.EntityConfigurations
                        .FromSqlRaw(
                            @"SELECT * FROM [EntityConfigurations] WITH (UPDLOCK, HOLDLOCK) 
                              WHERE [EntityType] = {0}",
                            (int)entityType)
                        .FirstOrDefaultAsync();

                    if (config == null)
                    {
                        // Auto-create default configuration for supported entity types
                        var existingConfig = await TryGetExistingConfigurationAsync(
                            entityType, transaction, baseDelayMilliseconds, cancellationToken);

                        if (existingConfig != null)
                        {
                            continue; // Retry the loop
                        }

                        // Create and return new configuration
                        return await CreateNewConfigurationAsync(entityType, transaction, cancellationToken);
                    }

                    // Increment and return the code
                    return await IncrementAndReturnCodeAsync(config, entityType, transaction, cancellationToken);
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    await HandleRetryAsync(transaction, attempt, maxRetries, baseDelayMilliseconds, entityType, ex, cancellationToken);
                }
                catch (Exception ex)
                {
                    await HandleRetryAsync(transaction, attempt, maxRetries, baseDelayMilliseconds, entityType, ex, cancellationToken);
                }
                finally
                {
                    // Dispose the transaction if we created it
                    transaction?.Dispose();
                }
            }

            // Should never reach here due to throw in loop, but required for compiler
            throw new EntityConfigurationException($"Failed to generate code for {entityType} - unexpected error after all retries");
        }
        /// <summary>
        /// Manages the data migration status in GlobalSettings table.
        /// Creates a new entry if "data_migration" field doesn't exist, otherwise updates the existing value.
        /// </summary>
        /// <param name="Status">The migration status to set (true/false)</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or failure with descriptive message</returns>
        public async Task<ApiResult<string>> DataMigrationAsync(DataMigratonStatusRequest request, CancellationToken cancellationToken)
        {
            const string fieldName = "data_migration";

            try
            {
                // Check if the data_migration field already exists
                var existingSetting = await _context.GlobalSettings
                    .FirstOrDefaultAsync(gs => gs.FieldName == fieldName, cancellationToken);

                string statusValue = request.Status.ToString().ToLower(); // "true" or "false"
                string operationMessage;

                if (existingSetting == null)
                {
                    // Create new entry with default value
                    var newSetting = new GlobalSettings
                    {
                        FieldName = fieldName,
                        FieldValue = statusValue
                    };

                    _context.GlobalSettings.Add(newSetting);
                    operationMessage = $"Created new data migration field with status: {request.Status}";
                }
                else
                {
                    // Update existing entry
                    string previousValue = existingSetting.FieldValue;
                    existingSetting.FieldValue = statusValue;
                    
                    _context.GlobalSettings.Update(existingSetting);
                    operationMessage = $"Updated data migration status from '{previousValue}' to '{statusValue}'";
                }

                // Save changes to database
                int affectedRows = await _context.SaveChangesAsync(cancellationToken);

                if (affectedRows > 0)
                {
                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = operationMessage,
                        Data = $"Data migration status set to: {request.Status}",
                        StatusCode = "200"
                    };
                }
                else
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Configuration updated",
                        Data = "Configuration updated",
                        StatusCode = "204"
                    };
                }
            }
            catch (DbUpdateException dbEx)
            {   

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Configuration updated failed",
                    Data = $"Configuration updated failed",
                    StatusCode = "500"
                };
            }
            catch (OperationCanceledException)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Operation was cancelled",
                    Data = "The migration status update was cancelled",
                    StatusCode = "408"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating migration status",
                    Data = $"Error: {ex.Message}",
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Retrieves the current data migration status from GlobalSettings table.
        /// Returns the boolean status value or indicates if the field doesn't exist.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing the current migration status as string</returns>
        public async Task<ApiResult<string>> GetDataMigrationCurrentStatusAsync(CancellationToken cancellationToken)
        {
            const string fieldName = "data_migration";

            try
            {
                // Use AsNoTracking for read-only operation to improve performance
                var migrationSetting = await _context.GlobalSettings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(gs => gs.FieldName == fieldName, cancellationToken);

                if (migrationSetting == null)
                {
                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "Data migration field not found",
                        Data = "false", // Default to false when not configured
                        StatusCode = "200"
                    };
                }

                // Parse the stored value to ensure it's a valid boolean
                if (bool.TryParse(migrationSetting.FieldValue, out bool migrationStatus))
                {
                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "Data migration status retrieved successfully",
                        Data = migrationStatus.ToString().ToLower(), // Return "true" or "false"
                        StatusCode = "200"
                    };
                }
                else
                {
                    // Handle invalid stored value
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Invalid data migration status value in database",
                        Data = migrationSetting.FieldValue ?? "null",
                        StatusCode = "422" // Unprocessable Entity
                    };
                }
            }
            catch (OperationCanceledException)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Operation was cancelled",
                    Data = "The migration status retrieval was cancelled",
                    StatusCode = "408"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving migration status",
                    Data = $"Error: {ex.Message}",
                    StatusCode = "500"
                };
            }
        }

        #region Private Helper Methods

        private static EntityConfiguration? CreateDefaultConfiguration(EntityTypeEnum entityType)
        {
            return entityType switch
            {
                EntityTypeEnum.Employee => new EntityConfiguration
                {
                    EntityType = EntityTypeEnum.Employee,
                    Prefix = "EMP",
                    StartNumber = 1000,
                    NumberOfDigits = 4
                },
                EntityTypeEnum.Student => new EntityConfiguration
                {
                    EntityType = EntityTypeEnum.Student,
                    Prefix = "STU",
                    StartNumber = 1000,
                    NumberOfDigits = 4
                },
                _ => null
            };
        }

        private async Task<EntityConfiguration?> TryGetExistingConfigurationAsync(
            EntityTypeEnum entityType,
            IDbContextTransaction? transaction,
            int baseDelayMilliseconds,
            CancellationToken cancellationToken = default)
        {
            var existingConfig = await _context.EntityConfigurations
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.EntityType == entityType, cancellationToken);

            if (existingConfig != null)
            {
                // Another transaction created it, rollback and retry
                if (transaction != null)
                {
                    await transaction.RollbackAsync(cancellationToken);
                }
                await Task.Delay(baseDelayMilliseconds, cancellationToken);
            }

            return existingConfig;
        }

        private async Task<(string Prefix, string Number)> CreateNewConfigurationAsync(
            EntityTypeEnum entityType,
            IDbContextTransaction? transaction,
            CancellationToken cancellationToken = default)
        {
            var config = CreateDefaultConfiguration(entityType);

            if (config == null)
            {
                if (transaction != null)
                {
                    await transaction.RollbackAsync(cancellationToken);
                }
                throw new EntityConfigurationException(
                    $"Entity configuration for {entityType} not found. " +
                    $"Please configure it in the database or contact administrator.");
            }

            _context.EntityConfigurations.Add(config);
            await _context.SaveChangesAsync(cancellationToken);

            if (transaction != null)
            {
                await transaction.CommitAsync(cancellationToken);
            }

            // Return the first number
            string initialNumber = config.StartNumber.ToString().PadLeft(config.NumberOfDigits, '0');
            return (config.Prefix, initialNumber);
        }

        private async Task<(string Prefix, string Number)> IncrementAndReturnCodeAsync(
            EntityConfiguration config,
            EntityTypeEnum entityType,
            IDbContextTransaction? transaction,
            CancellationToken cancellationToken = default)
        {
            // Capture the current number before incrementing
            int currentNumber = config.StartNumber;

            // Format current number with padding (e.g., 1000 -> "1000", 99 -> "0099")
            string formattedNumber = currentNumber.ToString().PadLeft(config.NumberOfDigits, '0');

            // Use raw SQL for guaranteed atomic update
            await _context.Database.ExecuteSqlRawAsync(
                @"UPDATE [EntityConfigurations] 
                  SET [StartNumber] = [StartNumber] + 1 
                  WHERE [Id] = {0} AND [EntityType] = {1}",
                config.Id,
                (int)entityType);

            // Commit transaction to release locks (only if we created it)
            if (transaction != null)
            {
                await transaction.CommitAsync(cancellationToken);
            }

            return (config.Prefix, formattedNumber);
        }

        private static async Task HandleRetryAsync(
            IDbContextTransaction? transaction,
            int attempt,
            int maxRetries,
            int baseDelayMilliseconds,
            EntityTypeEnum entityType,
            Exception ex,
            CancellationToken cancellationToken)
        {
            // Rollback transaction if it exists
            if (transaction != null)
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            // Throw if max retries reached
            if (attempt == maxRetries)
            {
                var errorMessage = ex is DbUpdateConcurrencyException
                    ? $"Failed to generate unique {entityType} code after {maxRetries} attempts due to high concurrency. Please try again."
                    : $"Failed to generate {entityType} code after {maxRetries} attempts.";

                throw new EntityConfigurationException($"{errorMessage} Error: {ex.Message}", ex);
            }

            // Exponential backoff: wait longer on each retry
            int delay = baseDelayMilliseconds * attempt;
            await Task.Delay(delay, cancellationToken);
        }

        #endregion

    }
}
