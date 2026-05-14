using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorTraining3.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public int MyNumber {  get; set; }
        public string MyHand {  get; set; }

        public string CpuHand {  get; set; }
        public string Result {  get; set; }

        private readonly string[] Hands = { "グー", "チョキ", "パー" };
        private readonly string[] results = { "あいこです", "あなたの負けです", "あなたの勝ちです" };
        public void OnGet()
        {
            Result = "選択待ち";
            CpuHand = "--";
            MyHand = "--";
        }

        public void OnPost() 
        {
            //if (!ModelState.IsValid)
            //{
            //    Result = "型変換に失敗しました。";
            //    return;
            //}

            int CpuNumber = new Random().Next(3);
            CpuHand = Hands[CpuNumber];
            MyHand = Hands[MyNumber];
            
            int diff = ((MyNumber - CpuNumber)+3)%3;
            //0:引き分け、1:負け、2:勝ち
            Result = results[diff];
        }
    }
}
