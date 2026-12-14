using System;
using MessagePack;
using MessagePack.Unity;


namespace UIDynamicEffect.Runtime
{
    public class Serialization : SingletonBase<Serialization>
    {
        /// <summary>
        /// MessagePack v4.1.1 构造静态 Unity FormatterFactory
        /// 作为参数在 Serialize 与 Deserialize 时传入
        /// </summary>
        static readonly MessagePackSerializerOptions UnityOptions =
            new MessagePackSerializerOptions(MessagePackFormatterFactory.DefaultAot.WithUnity());

        protected override void Init()
        {
            // 已将 v3.1.4 版本升级为 v4.1.1
            // 对于本项目，已无需再修改 Options
            // 同步更新: 1. 原有 UnionAttribute(int, Type) 改为 UnionTagAttribute(Type, int)
            //          2. Union 生成工具改为 [UnionTag(typeof({name}), {ID})]
            Log.Normal("MessagePack Init Finish!");
        }

        public byte[] Serialize<T>(T obj)
        {
            if (obj == null)
            {
                Log.Err("Serialize null obj!");
                return Array.Empty<byte>();
            }

            byte[] result = MessagePackSerializer.Serialize(obj, UnityOptions);
            return result;
        }

        public T Deserialize<T>(byte[] data)
        {
            if (data == null || data.Length == 0)
            {
                Log.Err("Deserialize data is null!");
                return default;
            }

            T result = MessagePackSerializer.Deserialize<T>(data, UnityOptions);
            return result;
        }
    }
}