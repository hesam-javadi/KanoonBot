using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanoonBotWindows
{
    public static class LoggerConfig
    {
        public static ILogger Logger { get; private set; }

        static LoggerConfig()
        {
            Logger = new LoggerConfiguration()
                .Enrich.FromLogContext()
                .WriteTo.Seq("http://195.177.255.109:5341",
                    apiKey: "I6GBm2ZJ59QQN5WcPJHJ")
                .CreateLogger();
        }
    }
}
