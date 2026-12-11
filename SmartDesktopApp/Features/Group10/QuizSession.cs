using System;

namespace SmartDesktopApp.Features.Group10
{
    /// <summary>
    /// 測驗結算與紀錄資料模型（組長制定之共用契約）
    /// </summary>
    public class QuizSession
    {
        /// <summary>
        /// 本次測驗總題數
        /// </summary>
        public int TotalQuestions { get; set; } = 0;

        /// <summary>
        /// 答對題數
        /// </summary>
        public int CorrectCount { get; set; } = 0;

        /// <summary>
        /// 正確率（0.0 ~ 100.0 或 0.0 ~ 1.0，請全組統一基準，預設採百分比 0~100）
        /// </summary>
        public float AccuracyRate { get; set; } = 0f;

        /// <summary>
        /// 測驗總分
        /// </summary>
        public int TotalScore { get; set; } = 0;

        /// <summary>
        /// 依據正確率取得對應的語系回饋 Key（嚴禁在此寫死顯示文字）
        /// 需由 UC_Group10 搭配 Core.LanguageManager.GetString() 轉換為顯示文字
        /// </summary>
        /// <returns>第 10 組專屬語系 Key</returns>
        public string GetFeedbackKey()
        {
            if (AccuracyRate >= 80f)
            {
                return "G10_FEEDBACK_HIGH";
            }
            else if (AccuracyRate >= 60f)
            {
                return "G10_FEEDBACK_MEDIUM";
            }
            else
            {
                return "G10_FEEDBACK_LOW";
            }
        }
    }
}