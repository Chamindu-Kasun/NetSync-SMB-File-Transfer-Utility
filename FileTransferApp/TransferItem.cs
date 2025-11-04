using System;
using System.Collections.Generic;

namespace FileTransferApp
{
    public class TransferConfig
    {
        public List<TransferItem> transfers { get; set; }
    }

    public class TransferItem
    {
        public string from_ip { get; set; }
        public string from_dir { get; set; }
        public string from_os { get; set; }
        public string from_username { get; set; }
        public string from_password { get; set; }

        public string to_ip { get; set; }
        public string to_dir { get; set; }
        public string to_os { get; set; }

        public string to_username { get; set; }
        public string to_password { get; set; }
        public int frequency { get; set; }
        public DateTime last_process_time { get; set; }
    }
}
