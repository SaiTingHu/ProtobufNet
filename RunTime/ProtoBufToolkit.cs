using ProtoBuf;
using System;
using System.IO;

namespace HT.ProtobufNet
{
    /// <summary>
    /// ProtoBuf工具箱
    /// </summary>
    public static class ProtoBufToolkit
    {
        /// <summary>
        /// 序列化对象为字节数组
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="inInstance">输入的对象实例</param>
        /// <returns>字节数组</returns>
        public static byte[] Serialize<T>(T inInstance)
        {
            byte[] bytes;
            using (MemoryStream memoryStream = new MemoryStream())
            {
                Serializer.Serialize(memoryStream, inInstance);
                bytes = memoryStream.ToArray();
            }
            return bytes;
        }
        /// <summary>
        /// 反序列化字节数组到对象
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="bytes">字节数组</param>
        /// <param name="outInstance">输出到对象实例</param>
        public static void Deserialize<T>(byte[] bytes, T outInstance)
        {
            outInstance = Serializer.Deserialize(bytes.AsSpan(), outInstance);
        }
    }
}