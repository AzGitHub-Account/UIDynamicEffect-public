// 此文件由工具生成.


namespace UIDynamicEffect.Runtime
{
	public partial class DataBehaviour
	{
		public virtual void Clone(IData source)
		{
			if (source is DataBehaviour s)
			{
				EnterTime = s.EnterTime;
				Duration = s.Duration;
				Loop = s.Loop;
				CurveName = s.CurveName;
			}
		}
	}
	public partial class DataBehaviourActive
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
			if (source is DataBehaviourActive s)
			{
				Active = s.Active;
			}
		}
	}
	public partial class DataBehaviourAlpha
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
			if (source is DataBehaviourAlpha s)
			{
				From = s.From;
				To = s.To;
			}
		}
	}
	public partial class DataBehaviourColor
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
			if (source is DataBehaviourColor s)
			{
				From = s.From;
				To = s.To;
			}
		}
	}
	public partial class DataBehaviourPlayMember
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
			if (source is DataBehaviourPlayMember s)
			{
				MemberName = s.MemberName;
			}
		}
	}
	public partial class DataBehaviourPosition
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
			if (source is DataBehaviourPosition s)
			{
				From = s.From;
				To = s.To;
			}
		}
	}
	public partial class DataBehaviourScale
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
			if (source is DataBehaviourScale s)
			{
				From = s.From;
				To = s.To;
			}
		}
	}
	public partial class DataBehaviourTextInit
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
			if (source is DataBehaviourTextInit s)
			{
				Text = s.Text;
			}
		}
	}
	public partial class DataBehaviourTextWriter
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
			if (source is DataBehaviourTextWriter s)
			{
				Label = s.Label;
			}
		}
	}
	public partial class DataComponent
	{
		public virtual void Clone(IData source)
		{
			if (source is DataComponent s)
			{
				Path = s.Path;
				if (DataBehaviours.Count > 0)
				{
					Log.Err("[CopyFrom] The List was reused, but it wasn't cleared.");
					DataBehaviours.Clear();
				}
				for (int i = 0; i < s.DataBehaviours.Count; i++)
				{
					var sourceDataBehaviour = s.DataBehaviours[i];
					var dataDataBehaviour = UnionFactory.CloneDataBehaviour(sourceDataBehaviour);
					DataBehaviours.Add(dataDataBehaviour);
				}
			}
		}
	}
	public partial class DataComponentNormal
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
		}
	}
	public partial class DataEntity
	{
		public virtual void Clone(IData source)
		{
			if (source is DataEntity s)
			{
				if (DataMembers.Count > 0)
				{
					Log.Err("[CopyFrom] The List was reused, but it wasn't cleared.");
					DataMembers.Clear();
				}
				for (int i = 0; i < s.DataMembers.Count; i++)
				{
					var sourceDataMember = s.DataMembers[i];
					var dataDataMember = UnionFactory.CloneDataMember(sourceDataMember);
					DataMembers.Add(dataDataMember);
				}
			}
		}
	}
	public partial class DataEntityNormal
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
		}
	}
	public partial class DataMember
	{
		public virtual void Clone(IData source)
		{
			if (source is DataMember s)
			{
				Name = s.Name;
				Time = s.Time;
				Loop = s.Loop;
				if (DataComponents.Count > 0)
				{
					Log.Err("[CopyFrom] The List was reused, but it wasn't cleared.");
					DataComponents.Clear();
				}
				for (int i = 0; i < s.DataComponents.Count; i++)
				{
					var sourceDataComponent = s.DataComponents[i];
					var dataDataComponent = UnionFactory.CloneDataComponent(sourceDataComponent);
					DataComponents.Add(dataDataComponent);
				}
			}
		}
	}
	public partial class DataMemberNormal
	{
		public override void Clone(IData source)
		{
			base.Clone(source);
		}
	}
}

