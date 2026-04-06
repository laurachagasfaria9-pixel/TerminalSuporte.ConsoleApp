using System;

namespace TerminalSuporte.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string comando = "";

            while (comando != "SAIR")
            {
                Menu();

                Console.Write("\nDigite um comando: ");
                comando = Console.ReadLine().ToUpper();

                switch (comando)
                {
                    case "PING":
                        ExecutarPing();
                        break;

                    case "RESET":
                        ReiniciarServidor();
                        break;

                    case "HELP":
                    case "?":
                        MostrarAjuda();
                        break;

                    case "SAIR":
                        Console.WriteLine("Encerrando sistema...");
                        break;

                    default:
                        NotificarErro($"Comando '{comando}' não reconhecido.");
                        Console.WriteLine("Digite 'HELP' para ver os comandos.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void Menu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== TERMINAL DE DIAGNÓSTICO v2.0 ===");
            Console.ResetColor();

            Console.WriteLine("\nSTATUS DO SISTEMA: [OPERACIONAL]\n");

            Console.WriteLine("COMANDOS DISPONÍVEIS:");
            Console.WriteLine("[PING]  - Testar conexão");
            Console.WriteLine("[RESET] - Reiniciar servidor (CRÍTICO)");
            Console.WriteLine("[HELP]  - Ajuda");
            Console.WriteLine("[SAIR]  - Fechar terminal");
        }

        static void ExecutarPing()
        {
            Console.Clear();
            Console.WriteLine("=== DIAGNÓSTICO DE REDE ===");
            Console.WriteLine("Formato esperado: xxx.xxx.xxx.xxx (Somente números e pontos)");

            Console.Write("\nDigite o IP de destino: ");
            string ip = Console.ReadLine();

            if (string.IsNullOrEmpty(ip) || !ip.Contains("."))
            {
                NotificarErro("IP inválido! Use o formato correto (ex: 192.168.0.1)");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n[IHC] Enviando pacotes para {ip}...");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Resposta recebida com sucesso! Latência: 15ms.");
            Console.ResetColor();

            Console.ReadKey();
        }

        static void ReiniciarServidor()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("!!! AVISO DE SEGURANÇA !!!");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nVocê solicitou o REBOOT do servidor.");
            Console.WriteLine("Isso desconectará todos os usuários.");
            Console.ResetColor();

            Console.Write("\nTem certeza? (S/N): ");
            string resposta = Console.ReadLine().ToUpper();

            if (resposta != "S")
            {
                Console.WriteLine("Operação cancelada.");
                Console.ReadKey();
                return;
            }

            Console.Write("\nDigite o usuário: ");
            string usuario = Console.ReadLine();

            Console.Write("Digite a senha: ");
            string senha = Console.ReadLine();

            if (usuario != "adm1" || senha != "adm123")
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\nVocê não tem permissão!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nReiniciando sistema...");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Servidor online novamente.");
            Console.ResetColor();

            Console.ReadKey();
        }

        static void MostrarAjuda()
        {
            Console.Clear();

            Console.WriteLine("=== CENTRAL DE AJUDA ===\n");
            Console.WriteLine("PING  - Testa a conexão com um IP.");
            Console.WriteLine("RESET - Reinicia o servidor (CUIDADO).");
            Console.WriteLine("SAIR  - Encerra o sistema.");
            Console.WriteLine("HELP  - Mostra esta tela.");

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
        }

        static void NotificarErro(string mensagem)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nERRO: {mensagem}");
            Console.ResetColor();
        }
    }
}