using System;
using System.Collections.Generic;

namespace Trabalho_01___Programação_de__Computadores
{
    internal class Program
    {
        class Tarefa
        {
            public string Descricao { get; set; }
            public DateTime Data { get; set; }
            public string Status { get; set; }
            public bool Concluida { get; set; } = false;
        }

        static List<Tarefa> tarefas = new List<Tarefa>();

        static void Main(string[] args)
        {
            Console.WriteLine("Vamos começar cadastrando sua primeira tarefa!");
            Console.Write("Deseja cadastrar agora? (Sim/Não): ");
            string iniciar = Console.ReadLine()?.Trim().ToLower();

            if (iniciar == "sim")
            {
                AdicionarTarefa();
            }
            else if (iniciar == "não" || iniciar == "nao")
            {
                Console.WriteLine("Tudo bem! Até a próxima.");
                return;
            }
            else
            {
                Console.WriteLine("Entrada inválida. Encerrando...");
                return;
            }


            while (true)
            {
                Console.WriteLine("\n MENU ");
                Console.WriteLine("1. Adicionar tarefa");
                Console.WriteLine("2. Ver tarefas");
                Console.WriteLine("3. Atualizar status de tarefa");
                Console.WriteLine("4. Sair");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        AdicionarTarefa();
                        break;
                    case "2":
                        MostrarTarefas();
                        break;
                    case "3":
                        AtualizarStatus();
                        break;
                    case "4":
                        Console.WriteLine("Muito obrigado e até logo!");
                        return;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }

        static void AdicionarTarefa()
        {
            Console.Write("Digite a descrição da tarefa: ");
            string descricao = Console.ReadLine();

            Console.Write("Digite a data da tarefa: ");
            string entradaData = Console.ReadLine();

            DateTime? data = string.IsNullOrWhiteSpace(entradaData)
                ? DateTime.Today
                : ParseDataFlexivel(entradaData);

            if (data == null)
            {
                Console.WriteLine("Data inválida. Tente novamente.");
                return;
            }

            Console.Write("Digite a hora (HH:mm): ");
            string horaDigitada = Console.ReadLine();

            if (!TimeSpan.TryParse(horaDigitada, out TimeSpan hora))
            {
                Console.WriteLine("Hora inválida.");
                return;
            }

            DateTime dataHora = data.Value.Date.Add(hora);

            Tarefa tarefa = new Tarefa
            {
                Descricao = descricao,
                Data = dataHora,
                Status = "Pendente",
                Concluida = false
            };

            tarefas.Add(tarefa);
            Console.WriteLine($"\nTarefa \"{descricao}\" adicionada com sucesso!\n");
        }

        static void MostrarTarefas()
        {
            if (tarefas.Count == 0)
            {
                Console.WriteLine("\nNenhuma tarefa cadastrada.");
                return;
            }

            Console.WriteLine("\n--- Tarefas Ativas ---");
            for (int i = 0; i < tarefas.Count; i++)
            {
                if (tarefas[i].Status != "Concluído")
                {
                    Console.WriteLine($"Tarefa {i + 1}: {tarefas[i].Descricao}");
                    Console.WriteLine($"Data: {tarefas[i].Data}");
                    Console.Write("Status: ");
                    PrintarStatusColorido(tarefas[i].Status);
                    Console.WriteLine();
                }
            }

            Console.WriteLine("\n--- Tarefas Concluídas ---");
            for (int i = 0; i < tarefas.Count; i++)
            {
                if (tarefas[i].Status == "Concluído")
                {
                    Console.WriteLine($"Tarefa {i + 1}: {tarefas[i].Descricao}");
                    Console.WriteLine($"Data: {tarefas[i].Data}");
                    Console.Write("Status: ");
                    PrintarStatusColorido(tarefas[i].Status);
                    Console.WriteLine();
                }
            }
        }

        static void AtualizarStatus()
        {
            if (tarefas.Count == 0)
            {
                Console.WriteLine("Nenhuma tarefa cadastrada.");
                return;
            }

            MostrarTarefas();

            Console.Write("Digite o número da tarefa que deseja atualizar: ");
            if (!int.TryParse(Console.ReadLine(), out int indice) || indice < 1 || indice > tarefas.Count)
            {
                Console.WriteLine("Número inválido.");
                return;
            }

            Console.Write("Digite o novo status (Pendente / Concluída / Atrasada): ");
            string entrada = Console.ReadLine()?.Trim().ToLower();

            string statusNormalizado = entrada switch
            {
                "concluido" => "Concluído",
                "concluida" => "Concluído",
                "feito" => "Concluído",
                "finalizado" => "Concluído",
                "pendente" => "Pendente",
                "atrasada" => "Atrasada",
                _ => null
            };

            if (statusNormalizado == null)
            {
                Console.WriteLine("Status inválido.");
                return;
            }

            tarefas[indice - 1].Status = statusNormalizado;
            Console.WriteLine("\nStatus atualizado com sucesso!");
            Console.WriteLine("Nova versão da tarefa:");
            Console.WriteLine($"Descrição: {tarefas[indice - 1].Descricao}");
            Console.WriteLine($"Data: {tarefas[indice - 1].Data}");
            Console.Write("Status: ");
            PrintarStatusColorido(tarefas[indice - 1].Status);
            Console.WriteLine();
        }

        static void PrintarStatusColorido(string status)
        {
            switch (status)
            {
                case "Concluído":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "Atrasada":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case "Pendente":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                default:
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine(status);
            Console.ResetColor();
        }

        static DateTime? ParseDataFlexivel(string entrada)
        {
            entrada = entrada.Trim();

            if (DateTime.TryParse(entrada, out DateTime dataFormatada))
                return dataFormatada;

            if (entrada.Length == 4 && int.TryParse(entrada, out _))
            {
                int dia = int.Parse(entrada.Substring(0, 2));
                int mes = int.Parse(entrada.Substring(2, 2));
                int ano = DateTime.Now.Year;

                try { return new DateTime(ano, mes, dia); } catch { return null; }
            }

            if (entrada.Length == 8 && int.TryParse(entrada, out _))
            {
                int dia = int.Parse(entrada.Substring(0, 2));
                int mes = int.Parse(entrada.Substring(2, 2));
                int ano = int.Parse(entrada.Substring(4, 4));

                try { return new DateTime(ano, mes, dia); } catch { return null; }
            }

            return null;
        }
    }
}
