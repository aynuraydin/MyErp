using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.Entities.AppClass
{
    public class ResultClass
    {
        public ResultClass()
        {
            messages = new List<string>();
        }
        public bool Result { get; set; }
        private List<string> messages { get; set; }

        public void AddMessage(string message)
        {
            messages.Add(message);
        }

        public List<string> GetMessagesList()
        {
            return messages;
        }

        public string GetMessagesString()
        {
            return string.Join(Environment.NewLine, messages);
        }
    }
}
