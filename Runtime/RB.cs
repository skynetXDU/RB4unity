
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

namespace SKYNET {

    public static class RB {
        private const string DLL = "rubberband4unity";

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int RB_StretchOffline(
            float[] inputInterleaved,
            int inputFrames,
            int channels,
            int sampleRate,
            float timeRatio,
            int useR3,
            int crispness,
            out IntPtr outputInterleaved,
            out int outputFrames
        );

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern void RB_FreeBuffer(IntPtr p);

        // 这个函数负责调用RB函数, 会起一个后台线程执行它
        private static float[] StretchTask(
            float [] inputInterleaved,
            int samplesPerChannel,
            int channels,
            int sampleRate,
            float timeRatio,
            int useR3,
            int crispness
        ) {
            int ok = RB_StretchOffline(inputInterleaved, samplesPerChannel, channels, sampleRate, timeRatio, useR3, crispness, out IntPtr outInterleaved, out int outSamplesPerChannel);
            if(ok == 0 || outInterleaved == IntPtr.Zero || outSamplesPerChannel <= 0) {
                Debug.LogError("RB_StretchOffline failed.");
                return null;
            }
            int outSamples = outSamplesPerChannel * channels;
            float[] output = new float[outSamples];
            Marshal.Copy(outInterleaved, output, 0, outSamples);
            RB_FreeBuffer(outInterleaved);
            return output;
        }

        /// <summary>
        /// 输入一个AudioClip, 输出一个倍速后的AudioClip
        /// </summary>
        /// <param name="clip">unity的AudioClip</param>
        /// <param name="speed">倍速, 定义是处理后的音频时长/处理前的音频时长</param>
        /// <param name="crispness">这是rubberband官方定义的一个参数, 参见这里https://breakfastquay.com/rubberband/usage.txt <br/>如果不懂(实际上我也不懂), 就保持默认值5</param>
        /// <param name="useR3">rubberband有两种引擎R2和R3, 官方说R3要好于R2, 实测确实如此, 但R3耗时更长 <br/> 当启用R3引擎时, crispness参数失效</param>
        /// <param name="enableLog"></param>
        /// <returns></returns>
        public static async Task<AudioClip> StrechClipAsync(AudioClip clip, float speed, bool useR3 = false, int crispness = 5, bool enableLog = true) {
            if(clip == null) return null;

            int channels = clip.channels;
            int sampleRate = clip.frequency;
            int samplesPerChannel = clip.samples;

            if(enableLog)
                Debug.Log($"正在对{clip.name}进行{speed}倍速处理, 输入{samplesPerChannel}帧, {channels}声道, {sampleRate}Hz");
            
            float[] inputInterleaved = new float[samplesPerChannel * channels];
            clip.GetData(inputInterleaved, 0);

            speed = Math.Max(speed, 0.1f);
            float timeRatio = 1.0f / speed;

            float[] outputInterleaved = await Task.Run(() => StretchTask(inputInterleaved, samplesPerChannel, channels, sampleRate, timeRatio, useR3 ? 1 : 0, crispness));
            
            if(enableLog)
                Debug.Log($"倍速完成, 输出{outputInterleaved.Length / channels}帧");
            
            AudioClip newClip = AudioClip.Create(
                $"{clip.name}_x{speed:0.00}",
                outputInterleaved.Length / channels,
                channels,
                sampleRate,
                stream:false
            );
            newClip.SetData(outputInterleaved, 0);
            return newClip;
        }
    }

}