using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace M7A7.Model
{
    public class LogApi
    {
        [Key]
        public int LogId { get; set; }
        public DateTime Date { get; set; }
        public string ApiToken { get; set; }
        public string ApiName { get; set; }
        public string ApiAction { get; set; }
        public string AppFilter { get; set; }
        public string AppReturnRegisterNumber { get; set; }
        public string UserName { get; set; }
    }
}
