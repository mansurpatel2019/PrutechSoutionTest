using System;
using System.Collections.Generic;
using System.Text;

namespace TCPListener.Model
{
    public class DataRow
    {
        public DateTime Timestamp { get; set; }
        public string Source { get; set; }
        public string Message { get; set; }
    }
}
