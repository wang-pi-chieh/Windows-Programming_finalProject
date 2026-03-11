using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
//先做只能玩一場
//player1只能check、call

//只在結束一輪之後才可以開下一張牌
//當今天player2進行加注，則player1只剩下fold、call、raise

namespace 期末專題
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
        }
        DialogResult ans = DialogResult.None;//MessageBox回傳值
        string result;
        //int boardCard1, boardCard2, boardCard3, boardCard4, boardCard5;

        int p1num1, p1num2, p1num3, p1num4, p1num5;
        int p2num1, p2num2, p2num3, p2num4, p2num5;
        //bool first = true; //true為player1，false為player2
        int pub1, pub2, pub3, pub4, pub5;
        int p1money = 2000;
        int p2money = 2000;

        int p1Bet, p2Bet, pot;

        bool raise1, raise2;
        bool banker = true; //表player1為莊家

        bool open1 = false;
        bool open2 = false;
        bool open3 = false;
        bool open4 = false;

        bool open6 = false;
        bool open7 = false;
        bool open8 = false;
        bool open9 = false;
        bool open10 = false;

        bool last = false;
        bool pass = false; //如果有人raise，對方call，則繼續翻牌

        private void pictureBox7_Click(object sender, EventArgs e) //公共牌2
        {
            if (open7)
            {
                //open8 = true;
                pictureBox7.Image = imageList1.Images[pub2 + ".png"];
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e) //公共牌3
        {
            if (open8)
            {
                //open9 = true;
                pictureBox8.Image = imageList1.Images[pub3 + ".png"];
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e) //公共牌4
        {
            if (open9)
            {
                pictureBox9.Image = imageList1.Images[pub4 + ".png"];
            }
        }

        private void pictureBox10_Click(object sender, EventArgs e) //公共牌5
        {
            if (open10)
            {
                pictureBox10.Image = imageList1.Images[pub5 + ".png"];
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e) //公共牌1
        {
            if (open6)
            {
                pictureBox6.Image = imageList1.Images[pub1 + ".png"];
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e) //player1_1
        {
            if (open1)
            {
                pictureBox1.Image = imageList1.Images[p1num1 + ".png"];
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e) //player2_1
        {
            if (open3)
            {
                pictureBox3.Image = imageList1.Images[p2num1 + ".png"];
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e) //player2_2
        {
            if (open4)
            {
                pictureBox4.Image = imageList1.Images[p2num2 + ".png"];
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e) //player1_2
        {
            if (open2)
            {
                pictureBox2.Image = imageList1.Images[p1num2 + ".png"];
            }
        }

        private void button1_Click(object sender, EventArgs e) //發牌
        {
            button1.Enabled = false;
            Random r = new Random();
            /*boardCard1 = r.Next(1, 53); //產生2~14的變數
            //boardCard2 = r.Next(1, 53);
            //boardCard3 = r.Next(1, 53);
            //boardCard4 = r.Next(1, 53);
            //boardCard5 = r.Next(1, 53);

            //p1num1 = r.Next(1, 53);
            //p1num2 = r.Next(1, 53);
            //p2num1 = r.Next(1, 53);
            //p2num2 = r.Next(1, 53);

            //pub1 = r.Next(1, 53);
            //pub2 = r.Next(1, 53);
            //pub3 = r.Next(1, 53);
            //pub4 = r.Next(1, 53);
            //pub5 = r.Next(1, 53);*/

            List<int> deck = Enumerable.Range(1, 52).OrderBy(x => r.Next()).ToList();
            p1num1 = deck[0]; 
            p1num2 = deck[1];
            p2num1 = deck[2]; 
            p2num2 = deck[3];

            pub1 = deck[4]; 
            pub2 = deck[5]; 
            pub3 = deck[6];
            pub4 = deck[7]; 
            pub5 = deck[8];

            button1.Enabled = false;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;

            p1Bet = 100;
            p2Bet = 100;
            p1money -= p1Bet;
            p2money -= p2Bet;
            pot = p1Bet + p2Bet;
            label3.Text = "籌碼: " + p1money;
            label4.Text = "下注: " + p1Bet;
            label6.Text = "籌碼: " + p2money;
            label7.Text = "下注: " + p2Bet;
            label8.Text = "底池: " + pot;

            //open1、open2在最後要改成是false，因為是電腦在玩
            open1 = true;
            open2 = true;

            open3 = true;
            open4 = true;
            open6 = true;
            open7 = true;
            open8 = true;

            //start.png: 撲克牌的背面
            pictureBox1.Image = imageList1.Images["start.png"];
            pictureBox2.Image = imageList1.Images["start.png"];
            pictureBox3.Image = imageList1.Images[p2num1 + ".png"];
            pictureBox4.Image = imageList1.Images[p2num2 + ".png"];

            pictureBox6.Image = imageList1.Images[pub1 + ".png"];
            pictureBox7.Image = imageList1.Images[pub2 + ".png"];
            pictureBox8.Image = imageList1.Images[pub3 + ".png"];
            pictureBox9.Image = imageList1.Images["start.png"];
            pictureBox10.Image = imageList1.Images["start.png"];

            player1_TakeAction();
        }

        private void button2_Click(object sender, EventArgs e) //fold(player2)
        {
            //label4.Text = "下注: 0";
            //label7.Text = "下注: 0";
            //p1money += pot;
            //pot = 0;
            //p1Bet = 0;
            //p2Bet = 0;
            DisablePlayer2Buttons();
            button1.Enabled = true;
            p1money += pot;
            pot = 0;
            p1Bet = 0;
            p2Bet = 0;

            label3.Text = "籌碼: " + p1money;
            label4.Text = "下注: " + p1Bet;
            label6.Text = "籌碼: " + p2money;
            label7.Text = "下注: " + p2Bet;
            label8.Text = "底池: " + pot;
            result = "Player 1 獲勝！";
            ans = MessageBox.Show(result);

            if (ans == DialogResult.OK)
            {
                DisablePlayer2Buttons();
                button1.Enabled = true;

                open1 = false;
                open2 = false;
                open3 = false;
                open4 = false;

                open6 = false;
                open7 = false;
                open8 = false;
                open9 = false;
                open10 = false;
            }
        }

        private void button3_Click(object sender, EventArgs e) //check(player2) //gpt
        {
            //button3.Enabled = false;
            if (!open10)
            {
                OpenNextCommunityCard();
                DisablePlayer2Buttons();
                player1_TakeAction();
            }
            else
            {
                DisablePlayer2Buttons();
                button1.Enabled = true;
                CheckWinner();
            }
            
        }

        private void button4_Click(object sender, EventArgs e) //call(跟注)(player2)  //gpt //可能要刪掉
        {
            int diff = p1Bet - p2Bet;
            if (p2money >= diff)
            {
                p2money -= diff;
                pot += diff;
                p2Bet += diff;
                label6.Text = "籌碼:" + p2money;
                label7.Text = "下注:" + p2Bet;
                DisablePlayer2Buttons();
                OpenNextCommunityCard();
                DisablePlayer2Buttons();

                player1_TakeAction();
            }
            else
            {
                p2money = 0;
                int temp=diff-p2money;
                pot += temp;
                p2Bet += temp;
                label6.Text = "籌碼:" + p2money;
                label7.Text = "下注:" + p2Bet;
                DisablePlayer2Buttons();
                OpenNextCommunityCard();
                DisablePlayer2Buttons();

                player1_TakeAction();
            }
            if (open10)
            {
                DisablePlayer2Buttons();
                button1.Enabled = true;
                CheckWinner();
            }
            
        }

        private void button5_Click(object sender, EventArgs e)  //raise(加注)(player2)
        {
            pass = true;
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                result = "尚未輸入加注金額";
                MessageBox.Show(result);
                return;
            }

            int raiseAmount;

            if (!int.TryParse(textBox1.Text, out raiseAmount))
            {
                result = "輸入格式錯誤，請重新輸入";
                MessageBox.Show(result);
                return;
            }
            if (raiseAmount == 0)
            {
                result = "請不要輸入0，請重新輸入";
                MessageBox.Show(result);
                return;
            }

            textBox1.Text = "";
            int totalRaise = raiseAmount + (p1Bet - p2Bet);
            if (p2money >= totalRaise)
            {
                p2money -= totalRaise;
                pot += totalRaise;
                p2Bet += totalRaise;
                label6.Text = "籌碼:" + p2money;
                label7.Text = "下注:" + p2Bet;
                label8.Text = "底池: " + pot;
                DisablePlayer2Buttons();
                if (open10)
                {
                    last = true;
                }
                player1_TakeAction();
            }
            else
            {
                result = "籌碼不足，請重新輸入";
                ans=MessageBox.Show(result);
            }
        }

        private void button6_Click(object sender, EventArgs e)  //結束
        {
            Application.Exit();
        }


        private void EnablePlayer2Buttons()
        {
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
        }

        private void DisablePlayer2Buttons()
        {
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
        }

        private void OpenNextCommunityCard()
        {
            if (!open6) { 
                open6 = true; 
                pictureBox6.Image = imageList1.Images[pub1 + ".png"]; 
                return; 
            }else if (!open7) { 
                open7 = true; 
                pictureBox7.Image = imageList1.Images[pub2 + ".png"]; 
                return; 
            }else if (!open8) { 
                open8 = true; 
                pictureBox8.Image = imageList1.Images[pub3 + ".png"]; 
                return; 
            }else if (!open9) { 
                open9 = true; 
                pictureBox9.Image = imageList1.Images[pub4 + ".png"]; 
                return; 
            }else if (!open10) { 
                open10 = true; 
                pictureBox10.Image = imageList1.Images[pub5 + ".png"]; 
                //CheckWinner();
                return;
            }
        }
        private void CheckWinner()
        {
            List<int> compare1 = new List<int> { p1num1, p1num2, pub1, pub2, pub3 };
            List<int> compare2 = new List<int> { p2num1, p2num2, pub1, pub2, pub3 };
            if (open9)
            {
                compare1.Add(pub4);
                compare2.Add(pub4);
            }
            if (open10)
            {
                compare1.Add(pub5);
                compare2.Add(pub5);
            }

            int p1Score = EvaluateHand(compare1.ToArray());
            int p2Score = EvaluateHand(compare2.ToArray());
            EvaluateEnd(compare1.ToArray(), compare2.ToArray());
            
            
            /*//if (p1Score > p2Score)
            //{
            //    p1money += pot;
            //    result = p1Score + " " + p2Score + " Player 1 獲勝！";
            //    //button1.Enabled = true;
            //    //button2.Enabled = false;
            //    //button3.Enabled = false;
            //    //button4.Enabled = false;
            //    //button5.Enabled = false;
            //    //button6.Enabled = false;

            //}
            //else if (p2Score > p1Score)
            //{
            //    p2money += pot;
            //    result = p1Score + " " + p2Score + " Player 2 獲勝！";
            //    //button1.Enabled = true;
            //    //button2.Enabled = false;
            //    //button3.Enabled = false;
            //    //button4.Enabled = false;
            //    //button5.Enabled = false;
            //    //button6.Enabled = false;
            //}
            //else
            //{
            //    p1money += pot / 2;
            //    p2money += pot / 2;
            //    result = p1Score + " " + p2Score + " 平手！";
            //}
            */

            pot = 0; p1Bet = 0; p2Bet = 0;
            label3.Text = "籌碼: " + p1money;
            label4.Text = "下注: 0";
            label6.Text = "籌碼: " + p2money;
            label7.Text = "下注: 0";
            label8.Text = "底池: " + pot;
            ans = MessageBox.Show(result);
            
            if(ans == DialogResult.OK)
            {
                //DisablePlayer2Buttons();
                //button1.Enabled = true;

                open1 = false;
                open2 = false;
                open3 = false;
                open4 = false;

                open6 = false;
                open7 = false;
                open8 = false;
                open9 = false;
                open10 = false;
            }

            
            DisablePlayer2Buttons();
            button1.Enabled = true;

            if (p1money <= 0)
            {
                result = "player1已無籌碼，遊戲將自動結束。";
                MessageBox.Show(result);
                Application.Exit();
            }
            else if (p2money <= 0)
            {
                result = "player2已無籌碼，遊戲將自動結束。";
                MessageBox.Show(result);
                Application.Exit();
            }
        }

        private int EvaluateHand(params int[] cards)
        {
            // 1. 轉換成點數（rank: 2~14）與花色（suit: 0~3）
            var ranks = cards.Select(card => (card - 1) / 4 + 2).ToList(); // 2~14
            var suits = cards.Select(card => (card - 1) % 4).ToList();     // 0~3

            // 2. 檢查同花（flush）
            var flushSuit = suits.GroupBy(s => s).FirstOrDefault(g => g.Count() >= 5);
            List<int> flushRanks = null;
            if (flushSuit != null)
            {
                flushRanks = cards
                    .Where((c, idx) => suits[idx] == flushSuit.Key)
                    .Select(c => (c - 1) / 4 + 2)
                    .Distinct()
                    .OrderByDescending(r => r)
                    .ToList();

                if (flushRanks.Contains(14))
                    flushRanks.Add(1);
            }

            // 3. 檢查順子（straight）
            var uniqRanks = ranks.Distinct().OrderByDescending(r => r).ToList();
            if (uniqRanks.Contains(14)) uniqRanks.Add(1); // A 當作 1
            int straightHigh = -1;
            for (int i = 0; i <= uniqRanks.Count - 5; i++)
            {
                if (uniqRanks.Skip(i).Take(5).SequenceEqual(Enumerable.Range(uniqRanks[i], 5).Reverse()))
                {
                    straightHigh = Math.Max(straightHigh, uniqRanks[i]);
                }
            }

            // 4. 檢查同花順（straight flush）
            int straightFlushHigh = -1;
            if (flushRanks != null)
            {
                for (int i = 0; i <= flushRanks.Count - 5; i++)
                {
                    if (flushRanks.Skip(i).Take(5).SequenceEqual(Enumerable.Range(flushRanks[i], 5).Reverse()))
                    {
                        straightFlushHigh = Math.Max(straightFlushHigh, flushRanks[i]);
                    }
                }
            }

            // 5. 分組次數
            var groups = ranks.GroupBy(x => x)
                              .OrderByDescending(g => g.Count())
                              .ThenByDescending(g => g.Key)
                              .ToList();
            //label10.Text = string.Join("\n", groups.Select(g => $"點數: {g.Key-1}, 次數: {g.Count()}"));


            //int score = 0;

            if (straightFlushHigh != -1)
                return 900 + straightFlushHigh;  // 同花順

            if (groups[0].Count() == 4)
                return 800 + groups[0].Key;      // 四條

            if (groups[0].Count() == 3 && groups.Count > 1 && groups[1].Count() >= 2)
                return 700 + groups[0].Key;      // 葫蘆

            if (flushRanks != null)
                return 600 + flushRanks[0];      // 同花

            if (straightHigh != -1)
                return 500 + straightHigh;       // 順子

            if (groups[0].Count() == 3)
                return 400 + groups[0].Key;      // 三條

            if (groups[0].Count() == 2 && groups.Count > 1 && groups[1].Count() == 2)
                return 300 + groups[0].Key;      // 兩對

            if (groups[0].Count() == 2)
                return 200 + groups[0].Key;      // 一對

            return 100 + groups[0].Key;          // 高牌
        }


        private void EvaluateEnd(int[] cards1, int[] cards2)
        {
            // 1. 轉換成點數（rank: 2~14）與花色（suit: 0~3）
            var ranks1 = cards1.Select(card => (card - 1) / 4 + 2).ToList(); // 2~14
            var suits1 = cards1.Select(card => (card - 1) % 4).ToList();     // 0~3

            var ranks2 = cards2.Select(card => (card - 1) / 4 + 2).ToList(); // 2~14
            var suits2 = cards2.Select(card => (card - 1) % 4).ToList();     // 0~3

            // 2. 檢查同花（flush）
            var flushSuit1 = suits1.GroupBy(s => s).FirstOrDefault(g => g.Count() >= 5);
            List<int> flushRanks1 = null;
            if (flushSuit1 != null)
            {
                flushRanks1 = cards1
                    .Where((c, idx) => suits1[idx] == flushSuit1.Key)
                    .Select(c => (c - 1) / 4 + 2)
                    .Distinct()
                    .OrderByDescending(r => r)
                    .ToList();

                if (flushRanks1.Contains(14))
                    flushRanks1.Add(1);
            }

            var flushSuit2 = suits2.GroupBy(s => s).FirstOrDefault(g => g.Count() >= 5);
            List<int> flushRanks2 = null;
            if (flushSuit2 != null)
            {
                flushRanks2 = cards2
                    .Where((c, idx) => suits2[idx] == flushSuit2.Key)
                    .Select(c => (c - 1) / 4 + 2)
                    .Distinct()
                    .OrderByDescending(r => r)
                    .ToList();

                if (flushRanks2.Contains(14))
                    flushRanks2.Add(1);
            }

            // 3. 檢查順子（straight）
            var uniqRanks1 = ranks1.Distinct().OrderByDescending(r => r).ToList();
            if (uniqRanks1.Contains(14)) uniqRanks1.Add(1); // A 當作 1
            int straightHigh1 = -1;
            for (int i = 0; i <= uniqRanks1.Count - 5; i++)
            {
                if (uniqRanks1.Skip(i).Take(5).SequenceEqual(Enumerable.Range(uniqRanks1[i], 5).Reverse()))
                {
                    straightHigh1 = Math.Max(straightHigh1, uniqRanks1[i]);
                }
            }

            var uniqRanks2 = ranks2.Distinct().OrderByDescending(r => r).ToList();
            if (uniqRanks2.Contains(14)) uniqRanks2.Add(1); // A 當作 1
            int straightHigh2 = -1;
            for (int i = 0; i <= uniqRanks2.Count - 5; i++)
            {
                if (uniqRanks2.Skip(i).Take(5).SequenceEqual(Enumerable.Range(uniqRanks2[i], 5).Reverse()))
                {
                    straightHigh2 = Math.Max(straightHigh2, uniqRanks2[i]);
                }
            }

            // 4. 檢查同花順（straight flush）
            int straightFlushHigh1 = -1;
            if (flushRanks1 != null)
            {
                for (int i = 0; i <= flushRanks1.Count - 5; i++)
                {
                    if (flushRanks1.Skip(i).Take(5).SequenceEqual(Enumerable.Range(flushRanks1[i], 5).Reverse()))
                    {
                        straightFlushHigh1 = Math.Max(straightFlushHigh1, flushRanks1[i]);
                    }
                }
            }

            int straightFlushHigh2 = -1;
            if (flushRanks2 != null)
            {
                for (int i = 0; i <= flushRanks2.Count - 5; i++)
                {
                    if (flushRanks2.Skip(i).Take(5).SequenceEqual(Enumerable.Range(flushRanks2[i], 5).Reverse()))
                    {
                        straightFlushHigh2 = Math.Max(straightFlushHigh2, flushRanks2[i]);
                    }
                }
            }

            // 5. 分組次數
            var groups1 = ranks1.GroupBy(x => x)
                              .OrderByDescending(g => g.Count())
                              .ThenByDescending(g => g.Key)
                              .ToList();

            var groups2 = ranks2.GroupBy(x => x)
                              .OrderByDescending(g => g.Count())
                              .ThenByDescending(g => g.Key)
                              .ToList();

            //label10.Text = string.Join("\n", groups.Select(g => $"點數: {g.Key - 1}, 次數: {g.Count()}"));


            //int score = 0;

            //==================同花順====================
            if (straightFlushHigh1 != -1 && straightFlushHigh2 != -1) 
            {
                if (straightFlushHigh1 > straightFlushHigh2)
                {
                    p1money += pot;
                    result = "Player 1 獲勝！";
                }else if(straightFlushHigh1 < straightFlushHigh2)
                {
                    p2money += pot;
                    result = "Player 2 獲勝！";
                }
                else
                {
                    p1money += pot / 2;
                    p2money += pot / 2;
                    result = "平手！";
                }
                return;
            }else if(straightFlushHigh1 != -1)
            {
                p1money += pot;
                result = "Player 1 獲勝！";
                return;
            }
            else if(straightFlushHigh2 != -1)
            {
                p2money += pot;
                result = "Player 2 獲勝！";
                return;
            }

            //====================四條=========================
            if (groups1[0].Count() == 4 && groups2[0].Count() == 4)
            {
                if (groups1[1].Key > groups2[1].Key)
                {
                    p1money += pot;
                    result = "Player 1 獲勝！";
                }
                else if (groups1[1].Key < groups2[1].Key)
                {
                    p2money += pot;
                    result = "Player 2 獲勝！";
                }
                else
                {
                    p1money += pot / 2;
                    p2money += pot / 2;
                    result = "平手！";
                }
                return;
            }
            else if(groups1[0].Count() == 4){
                p1money += pot;
                result = "Player 1 獲勝！";
                return;
            }
            else if(groups2[0].Count() == 4)
            {
                p2money += pot;
                result = "Player 2 獲勝！";
                return;
            }

            //====================葫蘆=========================
            if ((groups1[0].Count() == 3 && groups1.Count > 1 && groups1[1].Count() >= 2) && (groups2[0].Count() == 3 && groups2.Count > 1 && groups2[1].Count() >= 2))
            {
                if((groups1[0].Key == groups2[0].Key) && (groups1[1].Key == groups2[1].Key))
                {
                    p1money += pot / 2;
                    p2money += pot / 2;
                    result = "平手！";
                }else if(groups1[0].Key == groups2[0].Key)
                {
                    if(groups1[1].Key > groups2[1].Key)
                    {
                        p1money += pot;
                        result = "Player 1 獲勝！";
                    }else if(groups1[1].Key < groups2[1].Key)
                    {
                        p2money += pot;
                        result = "Player 2 獲勝！";
                    }
                }
                else if (groups1[1].Key > groups2[1].Key)
                {
                    p1money += pot;
                    result = "Player 1 獲勝！";
                }
                else if (groups1[1].Key < groups2[1].Key)
                {
                    p2money += pot;
                    result = "Player 2 獲勝！";
                }
                return;
            }
            else if (groups1[0].Count() == 3 && groups1.Count > 1 && groups1[1].Count() >= 2)
            {
                p1money += pot;
                result = "Player 1 獲勝！";
                return;
            }
            else if (groups2[0].Count() == 3 && groups2.Count > 1 && groups2[1].Count() >= 2)
            {
                p2money += pot;
                result = "Player 2 獲勝！";
                return;
            }

            //====================同花=========================
            if (flushRanks1 != null && flushRanks2 != null)
            {
                if (flushRanks1[0]> flushRanks2[0])
                {
                    p1money += pot;
                    result = "Player 1 獲勝！";
                }
                else if(flushRanks1[0] < flushRanks2[0])
                {
                    p2money += pot;
                    result = "Player 2 獲勝！";
                }
                else
                {
                    p1money += pot / 2;
                    p2money += pot / 2;
                    result = "平手！";
                }
                return;
            }
            else if(flushRanks1 != null)
            {
                p1money += pot;
                result = "Player 1 獲勝！";
                return;
            }
            else if(flushRanks2 != null)
            {
                p2money += pot;
                result = "Player 2 獲勝！";
                return;
            }


            //====================順子=========================
            if (straightHigh1 != -1 && straightHigh2 != -1)
            {
                if (straightHigh1 > straightHigh2)
                {
                    p1money += pot;
                    result = "Player 1 獲勝！";
                }
                else if (straightHigh1 < straightHigh2)
                {
                    p2money += pot;
                    result = "Player 2 獲勝！";
                }
                return;
            }
            else if (straightHigh1 != -1)
            {
                p1money += pot;
                result = "Player 1 獲勝！";
                return;
            }
            else if (straightHigh2 != -1)
            {
                p2money += pot;
                result = "Player 2 獲勝！";
                return;
            }


            //====================三條=========================
            if (groups1[0].Count() == 3 && groups2[0].Count() == 3)
            {
                if(groups1[0].Key > groups2[0].Key)
                {
                    p1money += pot;
                    result = "Player 1 獲勝！";
                }
                else if(groups1[0].Key < groups2[0].Key)
                {
                    p2money += pot;
                    result = "Player 2 獲勝！";
                }
                else if(groups1[0].Key == groups2[0].Key)
                {
                    int pair1 = groups1[0].Key;
                    int pair2 = groups2[0].Key;
                    // 取出剩下的 kicker，依點數由大至小排列，取前三張
                    var kickers1 = ranks1
                                  .Where(r => r != pair1)
                                  .OrderByDescending(r => r)
                                  .Take(2)
                                  .ToArray();

                    var kickers2 = ranks2
                                  .Where(r => r != pair2)
                                  .OrderByDescending(r => r)
                                  .Take(2)
                                  .ToArray();
                    if(kickers1[0] > kickers2[0])
                    {
                        p1money += pot;
                        result = "Player 1 獲勝！";
                    }
                    else if(kickers1[0] < kickers2[0])
                    {
                        p2money += pot;
                        result = "Player 2 獲勝！";
                    }
                    else if(kickers1[0] == kickers2[0])
                    {
                        if (kickers1[1] > kickers2[1])
                        {
                            p1money += pot;
                            result = "Player 1 獲勝！";
                        }
                        else if (kickers1[1] < kickers2[1])
                        {
                            p2money += pot;
                            result = "Player 2 獲勝！";
                        }else
                        {
                            p1money += pot / 2;
                            p2money += pot / 2;
                            result = "平手！";
                        }
                    }
                }
                return;
            }
            else if(groups1[0].Count() == 3)
            {
                p1money += pot;
                result = "Player 1 獲勝！";
                return;
            }
            else if(groups2[0].Count() == 3)
            {
                p2money += pot;
                result = "Player 2 獲勝！";
                return;
            }

            //====================兩對=========================
            if ((groups1[0].Count() == 2 && groups1.Count > 1 && groups1[1].Count() == 2) && (groups2[0].Count() == 2 && groups2.Count > 1 && groups2[1].Count() == 2))
            {
                if((groups1[0].Key == groups2[0].Key)&& (groups1[1].Key == groups2[1].Key))
                {
                    int pair11 = groups1[0].Key;
                    int pair21 = groups2[0].Key;
                    int pair12 = groups1[1].Key;
                    int pair22 = groups2[1].Key;
                    var kickers1 = ranks1
                                  .Where(r => r != pair11 && r != pair12)
                                  .OrderByDescending(r => r)
                                  .Take(1)
                                  .ToArray();

                    var kickers2 = ranks2
                                  .Where(r => r != pair21 && r != pair22)
                                  .OrderByDescending(r => r)
                                  .Take(1)
                                  .ToArray();

                    if (kickers1[0] == kickers2[0])
                    {
                        p1money += pot / 2;
                        p2money += pot / 2;
                        result = "平手！";
                    }
                    else if(kickers1[0] > kickers2[0])
                    {
                        p1money += pot;
                        result = "Player 1 獲勝！";
                    }
                    else if (kickers1[0] < kickers2[0])
                    {
                        p2money += pot;
                        result = "Player 2 獲勝！";
                    }
                }
                else if (groups1[0].Key == groups2[0].Key)
                {
                    if (groups1[1].Key > groups2[1].Key)
                    {
                        p1money += pot;
                        result = "Player 1 獲勝！";
                    }
                    else if (groups1[1].Key < groups2[1].Key)
                    {
                        p2money += pot;
                        result = "Player 2 獲勝！";
                    }
                }
                else if(groups1[1].Key == groups2[1].Key)
                {
                    if (groups1[0].Key > groups2[0].Key)
                    {
                        p1money += pot;
                        result = "Player 1 獲勝！";
                    }
                    else if (groups1[0].Key < groups2[0].Key)
                    {
                        p2money += pot;
                        result = "Player 2 獲勝！";
                    }
                }
                else
                {
                    if(groups1[0].Key > groups2[0].Key)
                    {
                        p1money += pot;
                        result = "Player 1 獲勝！";
                    }
                    else if(groups1[0].Key < groups2[0].Key)
                    {
                        p2money += pot;
                        result = "Player 2 獲勝！";
                    }
                }
                return;
            }
            else if (groups1[0].Count() == 2 && groups1.Count > 1 && groups1[1].Count() == 2)
            {
                p1money += pot;
                result = "Player 1 獲勝！";
                return;
            }
            else if (groups2[0].Count() == 2 && groups2.Count > 1 && groups2[1].Count() == 2)
            {
                p2money += pot;
                result = "Player 2 獲勝！";
                return;
            }
            //====================一對=========================
            
            if ((groups1[0].Count() == 2) && (groups2[0].Count() == 2))
            {
                int pair1 = groups1[0].Key;
                int pair2 = groups2[0].Key;
                // 取出剩下的 kicker，依點數由大至小排列，取前三張
                var kickers1 = ranks1
                              .Where(r => r != pair1)
                              .OrderByDescending(r => r)
                              .Take(3)
                              .ToArray();
                var kickers2 = ranks2
                              .Where(r => r != pair2)
                              .OrderByDescending(r => r)
                              .Take(3)
                              .ToArray();
                if (groups1[0].Key == groups2[0].Key)
                {
                    if ((kickers1[0] == kickers2[0]) && (kickers1[1] == kickers2[1]) && (kickers1[2] == kickers2[2]))
                    {
                        p1money += pot / 2;
                        p2money += pot / 2;
                        result = "平手！";
                    }
                    else if ((kickers1[0] == kickers2[0]) && (kickers1[1] == kickers2[1]))
                    {
                        if (kickers1[2] > kickers2[2])
                        {
                            p1money += pot;
                            result = "Player 1 獲勝！";
                        }
                        else if (kickers1[2] < kickers2[2])
                        {
                            p2money += pot;
                            result = "Player 2 獲勝！";
                        }
                    }
                    else if (kickers1[0] == kickers2[0])
                    {
                        if (kickers1[1] > kickers2[1])
                        {
                            p1money += pot;
                            result = "Player 1 獲勝！";
                        }
                        else if (kickers1[1] < kickers2[1])
                        {
                            p2money += pot;
                            result = "Player 2 獲勝！";
                        }
                    }
                    else
                    {
                        if (kickers1[0] > kickers2[0])
                        {
                            p1money += pot;
                            result = "Player 1 獲勝！";
                        }
                        else if (kickers1[0] < kickers2[0])
                        {
                            p2money += pot;
                            result = "Player 2 獲勝！";
                        }
                    }
                }
                else if(groups1[0].Key > groups2[0].Key)
                {
                    p1money += pot;
                    result = "Player 1 獲勝！";
                }
                else if(groups1[0].Key < groups2[0].Key)
                {
                    p2money += pot;
                    result = "Player 2 獲勝！";
                }
                return;
            }
            else if(groups1[0].Count() == 2)
            {
                p1money += pot;
                result = "Player 1 獲勝！";
                return;
            }
            else if(groups2[0].Count() == 2)
            {
                p2money += pot;
                result = "Player 2 獲勝！";
                return;
            }


            // 取出剩下的 kicker，依點數由大至小排列，取前五張
            var kickers01 = ranks1
                          .OrderByDescending(r => r)
                          .Take(5)
                          .ToArray();
            var kickers02 = ranks2
                          .OrderByDescending(r => r)
                          .Take(5)
                          .ToArray();
            for(int i = 0; i < 5; i++)
            {
                for(int j=0;j< 5; j++)
                {
                    if (kickers01[i] > kickers02[j])
                    {
                        p1money += pot;
                        result = "Player 1 獲勝！";
                        return;
                    }
                    else if (kickers01[i] < kickers02[j])
                    {
                        p2money += pot;
                        result = "Player 2 獲勝！";
                        return;
                    }
                }
            }
           
            return;
        }

        private string DecideActionByScore(int score)
        {
            if (score < 110)  // 高牌 + 低牌值 → 模擬勝率低於 10%  //fold
                return "fold";
            else if (score < 200)  // 高牌但牌值高 → 模擬勝率約 20%~30% //check
                if (p1Bet == p2Bet)
                {
                    return "check";
                }
                else
                {
                    return "call";
                }

            else if (score < 400)  // 一對、兩對 → 模擬勝率約 50%左右  //call
                if ((p1Bet - p2Bet) < 0)
                {
                    return "call";
                }
                else
                {
                    return "check";
                }
            else  // 三條以上 → 模擬勝率 > 75%  //raise
                return "raise";
        }
        private void player1_TakeAction()
        {
            List<int> aiCards = new List<int> { p1num1, p1num2, pub1, pub2, pub3 };
            if (open9)
            {
                aiCards.Add(pub4);
            }
            if (open10)
            {
                aiCards.Add(pub5);
            }

            int score = EvaluateHand(aiCards.ToArray());
            string action = DecideActionByScore(score);
            label9.Text = "電腦的動作: " + action;

            switch (action)
            {
                case "fold":
                    p2money += pot;
                    pot = 0;
                    p1Bet = 0;
                    p2Bet = 0;

                    label3.Text = "籌碼: " + p1money;
                    label4.Text = "下注: " + p1Bet;
                    label6.Text = "籌碼: " + p2money;
                    label7.Text = "下注: " + p2Bet;
                    label8.Text = "底池: " + pot;
                    result = "Player 2 獲勝！";
                    ans = MessageBox.Show(result);

                    if (ans == DialogResult.OK)
                    {
                        open1 = false;
                        open2 = false;
                        open3 = false;
                        open4 = false;

                        open6 = false;
                        open7 = false;
                        open8 = false;
                        open9 = false;
                        open10 = false;
                    }
                    DisablePlayer2Buttons();
                    button1.Enabled = true;
                    break;
                case "check":
                    button2.Enabled = true;
                    button3.Enabled = true;
                    button4.Enabled = false;
                    button5.Enabled = true;
                    break;
                case "call":
                    int diff = p2Bet - p1Bet;
                    if (p1money >= diff)
                    {
                        p1money -= diff;
                        pot += diff;
                        p1Bet += diff;
                        label3.Text = "籌碼:" + p1money;
                        label4.Text = "下注:" + p1Bet;
                        label8.Text = "底池: " + pot;
                        //OpenNextCommunityCard();
                    }
                    else
                    {
                        p1money = 0;
                        int tmp = diff - p1money;
                        pot += tmp;
                        p1Bet += tmp;
                        label3.Text = "籌碼:" + p1money;
                        label4.Text = "下注:" + p1Bet;
                        label8.Text = "底池: " + pot;
                    }
                    button2.Enabled = true;
                    button3.Enabled = true;
                    button4.Enabled = false;
                    button5.Enabled = true;

                    if (pass)
                    {
                        pass = false;

                        OpenNextCommunityCard();
                        player1_TakeAction();
                    }
                    break;
                case "raise":
                    // --- Raise ---
                    int raiseAmount = 100;
                    diff = p2Bet - p1Bet;
                    int totalRaise = diff + raiseAmount;

                    if (p1money >= totalRaise)
                    {
                        p1money -= totalRaise;
                        pot += totalRaise;
                        p1Bet += totalRaise;

                        label3.Text = "籌碼:" + p1money;
                        label4.Text = "下注:" + p1Bet;
                        label8.Text = "底池: " + pot;
                        //EnablePlayer2Buttons();  // 讓 player1 有機會跟注
                    }
                    button2.Enabled = true;
                    button3.Enabled = false;
                    button4.Enabled = true;
                    button5.Enabled = true;
                    break;
            }

            if (last && open10)
            {
                DisablePlayer2Buttons();
                button1.Enabled = true;
                CheckWinner();
                last = false;
            }
        }

    }
}
