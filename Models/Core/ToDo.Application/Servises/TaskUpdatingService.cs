using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Application.Abstachens.Services;
using ToDo.Application.Exceptions;
using ToDo.Domain.Entity;

namespace ToDo.Application.Servises
{
    public class TaskUpdatingService:ITaskUpdate
    {
        private readonly ITaskRepositori _taskRepositori;
        private readonly IUnitOfWork _unitOfWork;
        public TaskUpdatingService(ITaskRepositori taskRepositori, IUnitOfWork unitOfWork)
        {
            _taskRepositori = taskRepositori;
            _unitOfWork = unitOfWork;
        }

        public void RewriteDescription(Guid idTask,string description)
        {
            
            TaskEntity taskEntity = _taskRepositori.GetTask(idTask);
            taskEntity.ChangeDescription(description);

            

            _unitOfWork.Save();
        }

        public void RewriteTitle(Guid taskId, string title)
        {
            TaskEntity taskEntity = _taskRepositori.GetTask(taskId);
            taskEntity.ChangeTitle(title);

            if (taskEntity != null)
                throw new NotFoundApplicationException($"The task with id {taskId} was not found.");

            
            _unitOfWork.Save();
        }
    }
}
