// 此文件由工具生成.

using MessagePack;

namespace UIDynamicEffect.Runtime
{
	[UnionTag(typeof(DataBehaviourActive), 3006)]
	[UnionTag(typeof(DataBehaviourAlpha), 3004)]
	[UnionTag(typeof(DataBehaviourColor), 3005)]
	[UnionTag(typeof(DataBehaviourPlayMember), 3007)]
	[UnionTag(typeof(DataBehaviourPosition), 3002)]
	[UnionTag(typeof(DataBehaviourScale), 3003)]
	[UnionTag(typeof(DataBehaviourTextInit), 3008)]
	[UnionTag(typeof(DataBehaviourTextWriter), 3009)]
	public abstract partial class DataBehaviour { }


	[UnionTag(typeof(DataComponentNormal), 2001)]
	public abstract partial class DataComponent { }


	[UnionTag(typeof(DataEntityNormal), 101)]
	public abstract partial class DataEntity { }


	[UnionTag(typeof(DataMemberNormal), 1001)]
	public abstract partial class DataMember { }



	public static class UnionRegister
	{
		public static void RegisterAll()
		{
			RegisterBehaviour();
			RegisterComponent();
			RegisterEntity();
			RegisterMember();
		}

		private static void RegisterBehaviour()
		{
			UnionFactory.RegisterBehaviour<DataBehaviourActive, BehaviourActive>();
			UnionFactory.RegisterBehaviour<DataBehaviourAlpha, BehaviourAlpha>();
			UnionFactory.RegisterBehaviour<DataBehaviourColor, BehaviourColor>();
			UnionFactory.RegisterBehaviour<DataBehaviourPlayMember, BehaviourMemberTrigger>();
			UnionFactory.RegisterBehaviour<DataBehaviourPosition, BehaviourPosition>();
			UnionFactory.RegisterBehaviour<DataBehaviourScale, BehaviourScale>();
			UnionFactory.RegisterBehaviour<DataBehaviourTextInit, BehaviourTextInit>();
			UnionFactory.RegisterBehaviour<DataBehaviourTextWriter, BehaviourTextWriter>();
		}

		private static void RegisterComponent()
		{
			UnionFactory.Register<DataComponentNormal, ComponentNormal>();
		}

		private static void RegisterEntity()
		{
			UnionFactory.Register<DataEntityNormal, EntityNormal>();
		}

		private static void RegisterMember()
		{
			UnionFactory.Register<DataMemberNormal, MemberNormal>();
		}
	}
}

