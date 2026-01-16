using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToDoWinForms.Control
{
    public partial class TaskControl : UserControl
    {
        private readonly Guid _id;
        private readonly Action<Guid> _deleteCallBack;
        public TaskControl(Guid taskId,string title,string description,long? deadLine,bool isComplited, Action<Guid> deleteCallBack)
        {
            _id = taskId;
            _deleteCallBack = deleteCallBack;
            DelitButton.Click += OnDelitedButton;
            InitializeComponent();
            TaskGroup.Text = title;
            DescriptionLable.Text = description;
            TaskIsComplited.Checked = isComplited;
            DelitButton.Click += (s,e)=> deleteCallBack.Invoke(taskId);
           
            
        }

        private void OnDelitedButton(object? sender, EventArgs e)
        {
            
        }

    }
}
