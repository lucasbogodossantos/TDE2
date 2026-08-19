namespace MathGame
{
    public partial class MainPage : ContentPage
    {

        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        float fR = 0.0f;

        int iAcertouCont = 0;
        int iErrouCont = 0;

        Random rand = new Random();


        public MainPage()
        {
            InitializeComponent();

            GerarJogo();
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("ERRO", "Digite um número valido", "OK");
                return;
            }

            if(fResult == fR)
            {
                iAcertouCont++;
                lbAcertou.Text = "Acertos: " + Convert.ToString(iAcertouCont);
                imR.Source = "win.png";
            }
            else
            {
                iErrouCont++;
                lbErrou.Text = $"Errou: {iErrouCont}";
                imR.Source = "loose.png";
            }

            await Task.Delay(2000);
            imR.Source = "question.png";

            GerarJogo();
        }

        private void GerarJogo()
        {
            iLB1 = rand.Next(1, 10);
            iLB2 = rand.Next(1, 5);
            iLB3 = rand.Next(1, 10);

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            switch (iLB2)
            {
                case 1:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "+";
                    break;

                case 2:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "x";
                    break;

                case 3:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "x";
                    break;

                case 4:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "♦";
                    break;        
            }//fim do switch

            txR.Text = "";
        }

    }
}
