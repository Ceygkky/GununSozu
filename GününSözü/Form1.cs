using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GününSözü
{
    public partial class Form1 : Form
    {
        private List<string> quotes;
        private Random rnd;
        private int lastIndex = -1;
        public Form1()
        {
            InitializeComponent();
            rnd = new Random();
            InitQuotes();
            labelQuote.Text = "Günün sözü hazır! Sürpriz söz için tıkla.";
        }

        private void InitQuotes()
        {
            quotes = new List<string>
            {
                "Azimle başarılmayacak şey yoktur.",
                "Başarı, sabır ve emekle gelir.",
                "Kendini tanımak, tüm bilgeliğin başlangıcıdır.",
                "Her büyük değişim, küçük bir kararla başlar.",
                "Hayatını sadece sen değiştirebilirsin. Kimse senini için bunu yapamaz.",
                "Ne kadar çok şey yaparsanız o kadar çok şey kazanırsınız!",
                "Her gün yeni bir fırsattır.",
                "Umudu olanın yolu da vardır.",
                "Her şeye rağmen gülümse.",
                "Bugün attığın adım, yarını belirler.",
                "Her zorluk, içinde bir kolaylık saklar.",
                "Bugün birine iyilik yap, çünkü yarın senin de ihtiyacın olabilir.",
                "İyilik küçülmez, paylaşınca büyür."

            };
        }

        private void ShowRandomQuote()
        {
            if (quotes == null || quotes.Count == 0)
            {
                labelQuote.Text = "Sözler listesi boş.";
                return;
            }
            int idx;
            do
            {
                idx = rnd.Next(quotes.Count);
            } while (quotes.Count > 1 && idx == lastIndex);
            lastIndex = idx;
            labelQuote.Text = quotes[idx];

        }
        private void buttonShow_Click(object sender, EventArgs e)
        {
            ShowRandomQuote();
        }

       
    }
}
