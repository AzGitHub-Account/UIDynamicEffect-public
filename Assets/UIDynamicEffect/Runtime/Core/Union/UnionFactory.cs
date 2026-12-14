using System;
using System.Collections.Generic;


namespace UIDynamicEffect.Runtime
{
    public static class UnionFactory
    {
        #region logic
        public static Entity GetEntity(DataEntity o)
        {
            if (GetLogic(o) is Entity entity)
                return entity;
            return null;
        }

        public static Member GetMember(DataMember o)
        {
            if (GetLogic(o) is Member member)
                return member;
            return null;
        }

        public static Component GetComponent(DataComponent o)
        {
            if (GetLogic(o) is Component component)
                return component;
            return null;
        }

        public static Behaviour GetBehaviour(DataBehaviour o)
        {
            if (GetLogic(o) is Behaviour behaviour)
                return behaviour;
            return null;
        }

        public static void RecycleEntity(Entity o) { RecycleLogic(o); }
        public static void RecycleMember(Member o) { RecycleLogic(o); }
        public static void RecycleComponent(Component o) { RecycleLogic(o); }
        public static void RecycleBehaviour(Behaviour o) { RecycleLogic(o); }
        #endregion

        #region data
        public static DataEntity CloneDataEntity(DataEntity o)
        {
            if (GetData(o) is DataEntity result)
                return result;
            return null;
        }

        public static DataMember CloneDataMember(DataMember o)
        {
            if (GetData(o) is DataMember result)
                return result;
            return null;
        }

        public static DataComponent CloneDataComponent(DataComponent o)
        {
            if (GetData(o) is DataComponent result)
                return result;
            return null;
        }

        public static DataBehaviour CloneDataBehaviour(DataBehaviour o)
        {
            if (GetData(o) is DataBehaviour result)
                return result;
            return null;
        }

        public static void RecycleDataEntity(DataEntity o) { RecycleData(o); }
        public static void RecycleDataMember(DataMember o) { RecycleData(o); }
        public static void RecycleDataComponent(DataComponent o) { RecycleData(o); }
        public static void RecycleDataBehaviour(DataBehaviour o) { RecycleData(o); }
        #endregion

        #region register
        public static bool IsRegistered(IData o)
            => o != null &&
                (_getLogicFactories.ContainsKey(o.GetType()) ||
                _getDataFactories.ContainsKey(o.GetType()));

        public static void Register<T1, T2>()
            where T1 : class, IData, new()
            where T2 : LiveBase, new()
        {
            Type tData = typeof(T1);
            Type tLive = typeof(T2);
            _getDataFactories[tData] = (source) =>
            {
                T1 result = Pool.Instance.Get<T1>();
                result.Clone(source);
                return result;
            };
            _recycleDataFactories[tData] = (o) => { Pool.Instance.Recycle((T1)o); };

            _getLogicFactories[tData] = () => { return Pool.Instance.Get<T2>(); };
            _recycleLogicFactories[tLive] = (o) => { Pool.Instance.Recycle((T2)o); };
        }

        public static void RegisterBehaviour<TData, TLogic>()
            where TData : DataBehaviour, new()
            where TLogic : Behaviour<TData>, new()
        {
            Register<TData, TLogic>();
        }
        #endregion

        #region private
        private static IData GetData(IData o)
        {
            if (o != null && _getDataFactories.TryGetValue(o.GetType(), out Func<IData, IData> factory))
                return factory(o);
            return null;
        }

        private static LiveBase GetLogic(IData o)
        {
            if (o != null && _getLogicFactories.TryGetValue(o.GetType(), out Func<LiveBase> factory))
                return factory();
            return null;
        }

        private static void RecycleData(IData o)
        {
            if (o != null && _recycleDataFactories.TryGetValue(o.GetType(), out Action<IData> factory))
                factory(o);
            else
                Log.Warn($"[UnionFactory] Data recycle failed. data is {(o != null ? o.GetType().Name : "null")}");
        }

        private static void RecycleLogic(LiveBase o)
        {
            if (o != null && _recycleLogicFactories.TryGetValue(o.GetType(), out Action<LiveBase> factory))
                factory(o);
            else
                Log.Warn($"[UnionFactory] Logic recycle failed. logic is {(o != null ? o.GetType().Name : "null")}");
        }


        private static readonly Dictionary<Type, Func<IData, IData>> _getDataFactories = new Dictionary<Type, Func<IData, IData>>();
        private static readonly Dictionary<Type, Action<IData>> _recycleDataFactories = new Dictionary<Type, Action<IData>>();
        private static readonly Dictionary<Type, Func<LiveBase>> _getLogicFactories = new Dictionary<Type, Func<LiveBase>>();
        private static readonly Dictionary<Type, Action<LiveBase>> _recycleLogicFactories = new Dictionary<Type, Action<LiveBase>>();
        #endregion
    }
}