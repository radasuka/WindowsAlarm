namespace WindowsAlarmApp.Core.Services;

/// <summary>
/// 音声サービスインターフェース
/// </summary>
public interface IAudioService
{
    /// <summary>
    /// 音声ファイルを再生
    /// </summary>
    /// <param name="filePath">音声ファイルパス</param>
    /// <param name="loop">ループ再生するか</param>
    Task PlayAsync(string filePath, bool loop = false);

    /// <summary>
    /// システムサウンドを再生
    /// </summary>
    /// <param name="soundType">サウンドタイプ</param>
    Task PlaySystemSoundAsync(SystemSoundType soundType);

    /// <summary>
    /// 再生を停止
    /// </summary>
    Task StopAsync();

    /// <summary>
    /// 一時停止
    /// </summary>
    Task PauseAsync();

    /// <summary>
    /// 再生を再開
    /// </summary>
    Task ResumeAsync();

    /// <summary>
    /// 音量を設定（0-100）
    /// </summary>
    /// <param name="volume">音量</param>
    void SetVolume(int volume);

    /// <summary>
    /// 音量を取得
    /// </summary>
    /// <returns>現在の音量</returns>
    int GetVolume();

    /// <summary>
    /// フェードイン再生
    /// </summary>
    /// <param name="filePath">音声ファイルパス</param>
    /// <param name="fadeInSeconds">フェードイン時間（秒）</param>
    /// <param name="targetVolume">目標音量</param>
    Task FadeInAsync(string filePath, int fadeInSeconds, int targetVolume = 100);

    /// <summary>
    /// フェードアウト停止
    /// </summary>
    /// <param name="fadeOutSeconds">フェードアウト時間（秒）</param>
    Task FadeOutAsync(int fadeOutSeconds);

    /// <summary>
    /// 再生中かどうかを確認
    /// </summary>
    /// <returns>再生中の場合はtrue</returns>
    bool IsPlaying();

    /// <summary>
    /// 音声ファイルの妥当性をチェック
    /// </summary>
    /// <param name="filePath">音声ファイルパス</param>
    /// <returns>有効なファイルの場合はtrue</returns>
    Task<bool> ValidateAudioFileAsync(string filePath);

    /// <summary>
    /// 利用可能なシステムサウンドを取得
    /// </summary>
    /// <returns>システムサウンドのリスト</returns>
    IEnumerable<string> GetAvailableSystemSounds();
}

/// <summary>
/// システムサウンドタイプ
/// </summary>
public enum SystemSoundType
{
    /// <summary>
    /// デフォルト
    /// </summary>
    Default,

    /// <summary>
    /// 通知音
    /// </summary>
    Notification,

    /// <summary>
    /// エラー音
    /// </summary>
    Error,

    /// <summary>
    /// 警告音
    /// </summary>
    Warning,

    /// <summary>
    /// 情報音
    /// </summary>
    Information,

    /// <summary>
    /// 質問音
    /// </summary>
    Question
}