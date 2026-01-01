using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Configurations
{
    public class RabbitMQConfigurations
    {
        public string Server { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string QueueName { get; set; }
    }
}
