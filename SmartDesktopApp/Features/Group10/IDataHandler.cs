using System.Collections.Generic;

namespace SmartDesktopApp.Features.Group10
{
    /// <summary>
    /// 第 10 組資料存取介面契約（負責隔離檔案讀寫實作與業務邏輯）
    /// </summary>
    public interface IDataHandler
    {
        /// <summary>
        /// 讀取單字庫清單
        /// </summary>
        /// <returns>單字項目集合</returns>
        List<VocabularyItem> LoadWords();

        /// <summary>
        /// 儲存單字庫清單（含熟練度與錯題本狀態）
        /// </summary>
        /// <param name="words">欲儲存的單字項目集合</param>
        void SaveWords(List<VocabularyItem> words);

        /// <summary>
        /// 儲存單次測驗結算紀錄
        /// </summary>
        /// <param name="session">測驗結算結果物件</param>
        void SaveQuizRecord(QuizSession session);
    }
}