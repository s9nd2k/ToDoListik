using Microsoft.Extensions.DependencyInjection;
using OperationResults;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDo.Application.Abstachens.Features;

namespace ToDoWinForms.Forms
{
    public partial class AddForm : Form
    {
        private readonly IServiceScope _scope;
        private readonly IServiceProvider _provider;
        public AddForm(IServiceProvider provider)
        {
            _scope = provider.CreateScope();
            _provider = _scope.ServiceProvider;
            ButtonAdd.Click += OnAddCliked;
            InitializeComponent();
        }
        private void OnAddCliked(object sender, EventArgs e)
        {
            ITaskCreateFeature taskCreateFeature = _provider.GetRequiredService<ITaskCreateFeature>();
            string titl = title.Text;
            string description = Description.Text;
            long? deadline = ((DateTimeOffset)DeadLine.Value).ToUnixTimeSeconds();
            Result createRes = taskCreateFeature.Create(titl, description, deadline);
            if (createRes.IsFailure)
            {
                MessageBox.Show(createRes.Error.Message, "Create Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Creation Complited", "Create Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            _scope.Dispose();
            base.OnClosing(e);
        }
    }
}
