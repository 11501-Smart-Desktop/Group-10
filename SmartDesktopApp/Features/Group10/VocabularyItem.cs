using System;

namespace SmartDesktopApp.Features.Group10
{
    /// <summary>
    /// 單字學習項目資料模型（組長制定之共用契約）
    /// </summary>
    public class VocabularyItem
    {
        /// <summary>
        /// 單字唯一識別碼
        /// </summary>
        public string WordID { get; set; } = string.Empty;

        /// <summary>
        /// 英文單字拼寫
        /// </summary>
        public string English { get; set; } = string.Empty;

        /// <summary>
        /// 詞性（例如：n., v., adj.）
        /// </summary>
        public string PartOfSpeech { get; set; } = string.Empty;

        /// <summary>
        /// 單字解釋／定義
        /// </summary>
        public string Definition { get; set; } = string.Empty;

        /// <summary>
        /// 複習熟練度等級（數值越高代表越熟練）
        /// </summary>
        public int ReviewLevel { get; set; } = 0;

        /// <summary>
        /// 是否收錄於錯題本
        /// </summary>
        public bool IsInMistakeBook { get; set; } = false;
    }
}
