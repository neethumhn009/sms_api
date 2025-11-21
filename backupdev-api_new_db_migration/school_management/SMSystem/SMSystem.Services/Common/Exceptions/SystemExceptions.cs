using System;

namespace SMSystem.Services.Common.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message)
        {
            Errors = Array.Empty<string>();
        }

        public BadRequestException(string[] errors) : base("Multiple errors occurred. See error details.")
        {
            Errors = errors;
        }

        public string[]? Errors { get; set; }
    }
    public class NoDataFoundException : Exception
    {
        public NoDataFoundException(string message) : base(message)
        {
        }
    }
    public class SocketException : Exception
    {
        public SocketException(string message) : base(message)
        {
        }
    }
    public class UserAlreadyExistsException : Exception
    {
        public UserAlreadyExistsException() : base("User already exists.")
        {
        }
    }

    public class AlreadyAssignedExistsException : Exception
    {
        public AlreadyAssignedExistsException(string message) : base(message)
        {
        }
    }

}