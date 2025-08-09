using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transpro
{
    public class Logging
    {
        private static readonly object _lock = new object();
        public bool EnableLogging { get; set; } = true;
        public enum LogType { INFO, ERROR, WARNING, DEBUG }

        void Write(string Message, bool isDebug = false, bool isError = false, string MessageInfo = null)
        {
            if (this.EnableLogging)
            {

                var sb = new StringBuilder($"{DateTime.UtcNow.ToString("s", CultureInfo.InvariantCulture)} ");

                var msg = MessageInfo ?? "  ";
                sb.Append($"[{msg}] ");

                if (isDebug && isError)
                    sb.Append("WARN ");
                else if (isError && !isDebug)
                    sb.Append("ERROR ");
                else if (!isError && isDebug)
                    sb.Append("DEBUG ");
                else
                    sb.Append("INFO ");
                sb.Append(Message);
                Console.WriteLine(sb);
                sb.AppendLine();
                lock (_lock)
                    File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "tranpro_error.log"), sb.ToString());
            }
        }

        public void Write(string Message, LogType Type = LogType.INFO, string MessageInfo = null)
        {
            switch (Type)
            {
                case LogType.INFO:
                    Write(Message, false, false, MessageInfo);
                    break;
                case LogType.ERROR:
                    Write(Message, false, true, MessageInfo);
                    break;
                case LogType.WARNING:
                    Write(Message, true, true, MessageInfo);
                    break;
                case LogType.DEBUG:
                    Write(Message, true, false, MessageInfo);
                    break;
            }
        }
        public void Write(Exception Ex)
        {
            if (Ex == null) return;
            Write(Ex.Message, Logging.LogType.ERROR);
            if (Ex.InnerException != null)
                Write(Ex.InnerException.Message, Logging.LogType.INFO, "InnerEx");
            Write(Ex.StackTrace, Logging.LogType.INFO);
        }
    }
}
