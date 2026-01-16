using Microsoft.Extensions.DependencyInjection;
using OperationResults;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDo.Application.Abstachens.Features;
using ToDo.Application.Dtos;
using ToDoView.Abstraction.Delegates;
using ToDoView.Abstraction.View;
using ToDoWinForms.Control;

namespace ToDoWinForms.Forms
{
    public partial class TaskForms : Form,ITaskView
    {
        IServiceProvider _provider;
        IServiceScope _scope;
        public TaskForms(IServiceProvider provider)
        {
            InitializeComponent();
            _scope = provider.CreateScope();
            _provider = _scope.ServiceProvider;
            //AddButton.Click += (s, e) => AddClickedEvent?.Invoke(s, e);
            AddButton.Click += OnAddCliced;
            ReFresh.Click += OnReFreshCliked;
            
            
        }

        

        public event EventHandler AddClickedEvent;
        public event TaskDeletedDelegate TaskDeletedDelegateEvent;
        public event TaskEditClickedDelegated TaskEditClickedDelegatedEvent;
        public event EventHandler OpenEvent;
        public event EventHandler ExitEvent;
        public event TaskCheckIsComplitedDelegated TaskCheckIsComplitedDelegatedEvent;
        private void OnReFreshCliked(object? sender, EventArgs e)
        {
            LoadTasks();
        }
        private void OnAddCliced(object? sender,EventArgs e)
        {
            AddForm addForm = _provider.GetRequiredService<AddForm>();
            addForm.ShowDialog();
        }
        public void Exit()
        {
            Close();
            ExitEvent?.Invoke(this, EventArgs.Empty);
        }

        public void Open()
        {
            Show();
            OpenEvent?.Invoke(this, EventArgs.Empty);
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message,string.Empty,MessageBoxButtons.OK,MessageBoxIcon.Error);
        }

        public void ShowMessgae(string message)
        {
            MessageBox.Show(message, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ShowWarning(string message)
        {
            MessageBox.Show(message, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void OnDelitedTaskCliked(Guid taskId)
        {
            ITaskDeleteFeature taskDeleteFeature = _provider.GetRequiredService<ITaskDeleteFeature>();

            Result delitedResult = taskDeleteFeature.Delet(taskId);

            if (delitedResult.IsFailure)
            {
                MessageBox.Show(delitedResult.Error.Message, "Create Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Creation Complited", "Create Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        public void LoadTasks()
        {
            TaskListsCont.Controls.Clear();
            ITaskGetAllFeature taskget = _provider.GetRequiredService<ITaskGetAllFeature>();
            IReadOnlyCollection<TaskDto> tasks = (IReadOnlyCollection<TaskDto>)taskget.AllTask();


            foreach (TaskDto task in tasks) 
            {
                TaskControl taskControl = new TaskControl(task.Id, task.Ttile,task.Description,task.DeadLine,task.IsComplited, OnDelitedTaskCliked);
                TaskListsCont.Controls.Add(taskControl);
            }
        }

        
    }
}
