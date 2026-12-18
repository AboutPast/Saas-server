namespace Magic.Application.Service.Wechat.Dto
{
    public class GetWechatEncyclopediaInput
    {
        /// <summary>
        /// Id
        /// </summary>           
        public virtual long? Id { get; set; }

        /// <summary>
        /// 父Id
        /// </summary>           
        public virtual long? Pid { get; set; }

        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }
    }
}
