using LINGYUN.Abp.MessageService.Chat;
using LINGYUN.Abp.Rcs.RobotTasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.Uow;

namespace LINGYUN.Abp.MicroService.AllInOne.EventBus.Distributed
{
    public class RobotTaskCreateJoinMQEventHandler : ILocalEventHandler<EntityCreatedEventData<RobotTaskEto>>, ITransientDependency
    {
        private readonly IBackgroundJobManager _backgroundJobManager;

        public RobotTaskCreateJoinMQEventHandler(IBackgroundJobManager backgroundJobManager)
        {
            _backgroundJobManager = backgroundJobManager;
        }

        /// <summary>
        /// 接收添加机器人任务事件,添加到队列
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns></returns>
        [UnitOfWork]
        public async virtual Task HandleEventAsync(EntityCreatedEventData<RobotTaskEto> eventData)
        {
            await _backgroundJobManager.EnqueueAsync(new RobotTaskCreatedArgs { });
        }
    }
}
