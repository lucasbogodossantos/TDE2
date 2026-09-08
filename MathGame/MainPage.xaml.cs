namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        float fR = 0.0f;
        int iAcertouCount = 0;
        int iErrouCount = 0;
        int iPontos = 0;

        int iQuestaoAtual = 0;
        const int TOTAL_QUESTOES = 10;

        int iMin = 1;
        int iMax = 10;
        int iPontosBase = 10;

        List<int> lOperacoesDisponiveis = new List<int>();

        int iTempoRestante = 30;
        const int TEMPO_TOTAL = 30;
        IDispatcherTimer timer;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();
        }

        private void btIniciar_Clicked(object sender, EventArgs e)
        {
            lOperacoesDisponiveis.Clear();
            if (cbSoma.IsChecked) lOperacoesDisponiveis.Add(1);
            if (cbSubtracao.IsChecked) lOperacoesDisponiveis.Add(2);
            if (cbMultiplicacao.IsChecked) lOperacoesDisponiveis.Add(3);
            if (cbDivisao.IsChecked) lOperacoesDisponiveis.Add(4);

            if (lOperacoesDisponiveis.Count == 0)
            {
                DisplayAlert("ERRO", "Selecione pelo menos uma operação!", "OK");
                return;
            }

            switch (pkDificuldade.SelectedIndex)
            {
                case 0:
                    iMin = 1; iMax = 10; iPontosBase = 10;
                    break;
                case 1:
                    iMin = 1; iMax = 50; iPontosBase = 20;
                    break;
                case 2:
                    iMin = 1; iMax = 100; iPontosBase = 30;
                    break;
                default:
                    DisplayAlert("ERRO", "Selecione a dificuldade", "OK");
                    return;
            }

            iAcertouCount = 0;
            iErrouCount = 0;
            iPontos = 0;
            iQuestaoAtual = 0;

            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";
            lbPontos.Text = "Pontos: 0";

            painelConfig.IsVisible = false;
            painelFinal.IsVisible = false;
            painelJogo.IsVisible = true;

            GerarJogo();
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            float fResult;

            if (!float.TryParse(txR.Text, out fResult))
            {
                await DisplayAlert("ERRO", "Digite um número válido", "OK");
                return;
            }

            await ProcessarResposta(fResult);
        }

        private async Task ProcessarResposta(float? fResposta)
        {
            PararTimer();
            btOK.IsEnabled = false;

            bool acertou = fResposta.HasValue && fResposta.Value == fR;

            if (acertou)
            {
                iAcertouCount++;
                lbAcertou.Text = $"Acertos: {iAcertouCount}";
                imR.Source = "win.png";

                iPontos += iPontosBase + iTempoRestante;
                lbPontos.Text = $"Pontos: {iPontos}";
            }
            else
            {
                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";
                imR.Source = "loose.png";
            }

            await Task.Delay(2000);
            imR.Source = "question.png";
            btOK.IsEnabled = true;

            if (iQuestaoAtual >= TOTAL_QUESTOES)
                MostrarResultadoFinal();
            else
                GerarJogo();
        }

        public void GerarJogo()
        {
            iQuestaoAtual++;
            lbProgresso.Text = $"Questão {iQuestaoAtual}/{TOTAL_QUESTOES}";
            pbProgresso.Progress = (double)iQuestaoAtual / TOTAL_QUESTOES;

            iLB1 = rand.Next(iMin, iMax + 1);
            iLB3 = rand.Next(iMin, iMax + 1);

            int iOperacao = lOperacoesDisponiveis[rand.Next(lOperacoesDisponiveis.Count)];

            switch (iOperacao)
            {
                case 1:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "+";
                    break;

                case 2:
                    if (iLB1 < iLB3)
                    {
                        int iTemp = iLB1;
                        iLB1 = iLB3;
                        iLB3 = iTemp;
                    }
                    fR = (iLB1 - iLB3);
                    lb2.Text = "-";
                    break;

                case 3:
                    fR = (iLB1 * iLB3);
                    lb2.Text = "*";
                    break;

                case 4:
                    if (iLB3 == 0) iLB3 = 1;
                    iLB1 = iLB3 * rand.Next(1, 10);
                    fR = (Convert.ToSingle(iLB1) / Convert.ToSingle(iLB3));
                    lb2.Text = "÷";
                    break;
            }

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            txR.Text = "";
            IniciarTimer();
        }

        private void IniciarTimer()
        {
            iTempoRestante = TEMPO_TOTAL;
            AtualizarVisualTimer();

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            iTempoRestante--;
            AtualizarVisualTimer();

            if (iTempoRestante <= 0)
            {
                PararTimer();
                await ProcessarResposta(null);
            }
        }

        private void AtualizarVisualTimer()
        {
            lbTimer.Text = $"{iTempoRestante}s";

            if (iTempoRestante <= 5)
                lbTimer.TextColor = Colors.Red;
            else
                lbTimer.TextColor = Colors.Blue;
        }

        private void PararTimer()
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Tick -= Timer_Tick;
            }
        }

        private void MostrarResultadoFinal()
        {
            double dPercentual = (double)iAcertouCount / TOTAL_QUESTOES * 100;
            string sClassificacao;

            if (dPercentual >= 90) sClassificacao = "Excelente!";
            else if (dPercentual >= 70) sClassificacao = "Muito Bom!";
            else if (dPercentual >= 50) sClassificacao = "Bom";
            else if (dPercentual >= 30) sClassificacao = "Regular";
            else sClassificacao = "Precisa Melhorar";

            lbResultado.Text = $"Acertos: {iAcertouCount}/{TOTAL_QUESTOES}\n" +
                                $"Erros: {iErrouCount}/{TOTAL_QUESTOES}\n" +
                                $"Pontuação Final: {iPontos} pontos";
            lbClassificacao.Text = sClassificacao;

            painelJogo.IsVisible = false;
            painelFinal.IsVisible = true;
        }

        private void btJogarNovamente_Clicked(object sender, EventArgs e)
        {
            painelFinal.IsVisible = false;
            painelConfig.IsVisible = true;
        }
    }
}