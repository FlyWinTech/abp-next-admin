using LINGYUN.Abp.Rcs.RobotTasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.Domain.Entities.Events.Distributed;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.EventBus.Local;
using Volo.Abp.Users;

namespace LINGYUN.Abp.MicroService.AllInOne.EventBus.Distributed
{
    public class RobotTaskCreateEventHandler : IDistributedEventHandler<EntityCreatedEto<RobotTaskEto>>, ITransientDependency
    {
        private readonly ILocalEventBus _localEventBus;
        public RobotTaskCreateEventHandler(
            ILocalEventBus localEventBus)
        {
            _localEventBus = localEventBus;
        }
        /// <summary>
        /// 接收添加机器人任务事件,发布本地事件
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns></returns>
        public async Task HandleEventAsync(EntityCreatedEto<RobotTaskEto> eventData)
        {
            var localRobotTaskCreateEventData = new EntityCreatedEventData<RobotTaskEto>(eventData.Entity);
            await _localEventBus.PublishAsync(localRobotTaskCreateEventData);
        }
    }
}
