namespace SMSystem.Entity.ModelDTO.NoticeDTO
{
    public class NoticeHomeworkCountResponse
    {
        public int NoticeCount { get; set; }
        public int HomeworkCount { get; set; }
        public int Total => NoticeCount + HomeworkCount;
    }
}
