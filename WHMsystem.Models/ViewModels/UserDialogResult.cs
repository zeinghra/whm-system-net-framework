using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WHMsystem.Models.ViewModels
{
    public class UserDialogResult
    {
        public User user {  get; set; }
        public bool IsEditMode { get; set; }
    }
}
