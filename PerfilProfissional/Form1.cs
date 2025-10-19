using System.Globalization;
using System.Text;

namespace PerfilProfissional
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void btnGerar_Click(object sender, EventArgs e) // metodo que ira rodar os codigos, quando clicar no button gerar
        {
            // String -> Variaveis do tipo texto.
            // Variaveis para usarmos nos inputs
            string nome;
            string area;

            // Trim remove espaços em branco, antes e depois dos textos.
            // Capturando os dados digitados pelo usuario.
            /*
             * O método Trim() serve para remover caracteres de espaço em branco (como espaços, tabulações e quebras de linha).
             * Do início e do fim de uma cadeia de caracteres (string). 
             * Ele retorna uma nova string com esses caracteres removidos, mas não modifica a string original. 
             */
            nome = (txtName.Text).Trim();
            area = (txtArea.Text).Trim();

            // DateTime
            // Captura a data digitada pelo usuario.
            // O tipo DateTime, formata a data usuario.
            DateTime nascimento = dateTime.Value;

            //INT e Decimal

            // Tipo Int é um tipo inteiro ex:(1,2,3.....)
            // Tipo Decimal é um tipo quebrado de numero ex: (0,5 - 1214,25)
           
            

            if(txtAnos.Text == "")
            {
                MessageBox.Show("Preencha o campo de experiencia em anos");
                txtAnos.Focus();
                return;
            }

            int anosExp = Convert.ToInt32(txtAnos.Text);
            decimal pretensao = Convert.ToDecimal(txtPretensao.Text);

            //Estrutura de Condicional

            // BOOL
            // Captura a resposta do usuario, se ele pode viajar ou não;
            // No caso como tipo Boolean, retorna true ou false;
            bool podeViajar = chkViajar.Checked;

            // CHAR
            // Captura a inicial do nome, digitado pelo usuario tambem.
            char inicial = txtInicial.Text[0];

            //Tratamento de Dados

            //Variavel que recebe o metodo "CalcularIdade", passando como parametro a data de nascimento.
            int idade = CalcularIdade(nascimento);

            //Variavel que faz o calculo de quantos anos, usuario possivel experiencia no trabalho.
            int expTrab = DateTime.Now.Year - anosExp;

            // Variavel que recebe o camp (pretensao) o digitado pelo usuario e ja formata para R$.
            string pretensaoFmt = (pretensao.ToString("C2", CultureInfo.CurrentCulture));

            //Variavel que recebe IFTernario com Sim ou não na resposta.
            string viajarTxt = podeViajar ? "Sim" : "Não";

            // variavel que recebe o nome do usuario, e corta com o primeiro espaço, utiliznado o Split, assim capturando, apenas o primeiro nome.
            string primeiroNome = nome.Split(' ')[0];

            //Variavel que recebe primeiro nome + inicial, e deixa tudo minusculo (ToLower), criando o usuarioLogin
            string username = ($"{primeiroNome}.{inicial}").ToLower();

            //GERAR CARTÃO DE PERFIL

            // Campo de impressão em tela. 
            // Criamos a variavel, sb depois instanciamos com o metodo StringBuilder, assim passando os campos para serão impressos.
            var sb = new StringBuilder();
            sb.AppendLine("===================");
            sb.AppendLine("PERFIL PROFISSIONAL");
            sb.AppendLine("===================");
            sb.AppendLine($"Nome: {nome}");
            sb.AppendLine($"Idade: {idade}");
            sb.AppendLine($"Anos de Experiência: {anosExp} Anos");
            sb.AppendLine($"Pretensão: {pretensaoFmt}");
            sb.AppendLine($"Viaja a trabalho: {viajarTxt}");
            sb.AppendLine("-----------------------------");
            sb.AppendLine($"Username: {username}@senac.com.br");
            sb.AppendLine($"Data Nascimento: {nascimento:d}");
            sb.AppendLine($"Inicio de Carreira: {expTrab}");
            sb.AppendLine($"Perfil Gerado em: {DateTime.Now}");

            txtSaida.Text = sb.ToString();

            // Aqui ao clicar em Gerar, o button Gerar Fica inativo.
            btnGerar.Enabled = false;

        }

        // Metodo para calcular a idade.
        private int CalcularIdade(DateTime nasc)
        {
            int idade = DateTime.Now.Year - nasc.Year;
            return idade;
        }

        // Metodo que ao clicar limpa todos os campos, para usuario digitar novamente.
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            DateTime today = (DateTime.Now);
            txtName.Clear();
            txtArea.Clear();
            txtPretensao.Clear();
            txtInicial.Clear();
            txtAnos.Clear();
            dateTime.Text = today.ToString();
            chkViajar.Checked = false;
            txtSaida.Clear();

            // Ativa novamente o button Gerar
            btnGerar.Enabled = true;
        }
    }
}
