namespace RemoteDownloader.Share
{
    public class Commons
    {
        public enum DownloadType
        {
            HTTP,
            FTP,
            SFTP,
            Torrent,
            Magnet
        }

        public enum DownloadStatus
        {
            Pending,
            InProgress,
            Completed,
            Failed,
            Canceled
        }

        public enum FileType
        {
            Document,
            Image,
            Video,
            Audio,
            Archive,
            Other
        }


    }
}
