### unity变速不变调插件

unity自带的API做不到变速不变调，这里用rubberband封装了一个插件，实现变速不变调。

#### 使用
在unity中用https://github.com/skynetXDU/RB4unity.git 这个url安装，然后`using SKYNET;`就可以用这个函数了：

```csharp
/// <summary>
/// 输入一个AudioClip, 输出一个倍速后的AudioClip
/// </summary>
/// <param name="clip">unity的AudioClip</param>
/// <param name="speed">倍速, 定义是处理后的音频时长/处理前的音频时长</param>
/// <param name="crispness">这是rubberband官方定义的一个参数, 参见这里https://breakfastquay.com/rubberband/usage.txt <br/>如果不懂(实际上我也不懂), 就保持默认值5</param>
/// <param name="useR3">rubberband有两种引擎R2和R3, 官方说R3要好于R2, 实测确实如此, 但R3耗时更长 <br/> 当启用R3引擎时, crispness参数失效</param>
/// <param name="enableLog"></param>
/// <returns></returns>
public static async Task<AudioClip> StrechClipAsync(AudioClip clip, float speed, bool useR3 = false, int crispness = 5, bool enableLog = true);
```

使用时，传入一个clip和目标倍速，这个函数就会返回倍速好的newClip，直接`audioSource.clip = newClip`就行了；

如果要更好的效果，让`useR3=true`，但处理速度会变慢；

这是一个异步函数，注意`await`

#### 源码
- 我对rubberband的封装在这里：https://github.com/skynetXDU/rubberband4unity ，这里我裁剪掉了原版库里用不到的配置，用这个仓库可以编译出Runtime/Plugins文件夹下的二进制文件，详情参考[这里](https://github.com/skynetXDU/rubberband4unity/blob/default/rubberband4unity/build.md)
- rubberband源码在这里：https://github.com/breakfastquay/rubberband
- 注意GPL许可，如果商业应用，要向rubberband取得许可证
