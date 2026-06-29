using System.Collections.Concurrent;
using System.Formats.Asn1;

namespace Exercicios;

class Program
{
    static void Main(string[] args)
    {
        Exercicio18();
    }
    
    //18. Faça um Programa que peça uma data no formato dd/mm/aaaa e determine se a mesma é uma data válida.
    static void Exercicio18()
    {
        Console.WriteLine("***** VERIFICAÇÃO DE DATA *****");
        Console.WriteLine("Digite uma data no formato dd/mm/aaaa: ");
        string data = Console.ReadLine();
        string [] dataDividida = data.Split("/");

        if (dataDividida.Length != 3)
        {
            Console.WriteLine("Você digitou uma data inválida ou em um formato diferente de dd/mm/aaaa. Tente novamente!");
            return;
        }
        else
        {
            if (!int.TryParse(dataDividida[0], out int dia))
            {
                Console.WriteLine("Você digitou uma data inválida. Tente novamente!");
                return;
            }
            if (!int.TryParse(dataDividida[1], out int mes))
            {
                Console.WriteLine("Você digitou uma data inválida. Tente novamente!");
                return;
            }
            if (!int.TryParse(dataDividida[2], out int ano))
            {
                Console.WriteLine("Você digitou uma data inválida. Tente novamente!");
                return;
            }
            
            if (mes < 1 || mes > 12 || ano < 0)
            {
                Console.WriteLine("Você digitou uma data inválida. Tente novamente!");
                return;
            }
            
            int maximoDias = 0;
            if (mes == 01 || mes == 03 || mes == 05 || mes == 07 || mes == 08 || mes == 10 || mes == 12)
            {
                maximoDias = 31;
            } else if (mes == 04 || mes == 06 || mes == 09 || mes == 11)
            {
                maximoDias = 30;
            }
            else
            {
                if ((ano % 4 == 0 && ano % 100 != 0) || (ano % 400 == 0))
                {
                    maximoDias = 29;
            
                }
                else
                {
                    maximoDias = 28;
                }
            }

            if (dia < 1 || dia > maximoDias)
            {
                Console.WriteLine("Você digitou uma data inválida. Tente novamente!");
            } 
            else
            {
                Console.WriteLine($"{dia:D2}/{mes:D2}/{ano:D4} é uma data válida!");
            }
        }
    }
    
    //17. Faça um Programa que peça um número correspondente a um determinado ano e em seguida informe se este ano é ou não bissexto
    static void Exercicio17()
    {
        Console.WriteLine("***** VERIFICAÇÃO DE ANO BISSEXTO *****");
        Console.WriteLine("Digite o ano para saber se ele é bissexto: ");
        if (!int.TryParse(Console.ReadLine(), out int ano))
        {
            Console.WriteLine("Por favor, digite um ano válido.");
            return;
        }

        if ((ano % 4 == 0 && ano % 100 != 0) || (ano % 400 == 0))
        {
            Console.WriteLine($"O ano {ano} é um ano bissexto.");
            
        }
        else
        {
            Console.WriteLine($"O ano {ano} não é bissexto.");
        }
    }
    
    //16. Faça um programa que calcule as raízes de uma equação do segundo grau, na forma ax2 + bx + c.
    //    O programa deverá pedir os valores de a, b e c e fazer as consistências, informando ao utilizador nas seguintes situações:
    //    Se o utilizador informar o valor de A igual a zero, a equação não é do segundo grau e o programa não deve fazer pedir os demais valores, sendo encerrado;
    //    Se o delta calculado for negativo, a equação não possui raizes reais. Informe ao utilizador e encerre o programa;
    //    Se o delta calculado for igual a zero a equação possui apenas uma raiz real; informe-a ao utilizador;
    //    Se o delta for positivo, a equação possui duas raízes reais; informe-as ao utilizador.
    static void Exercicio16()
    {
        Console.WriteLine("***** CÁLCULO DE EQUAÇÃO DO SEGUNDO GRAU *****");
        Console.WriteLine("Digite o valor de a:");
        if (!double.TryParse(Console.ReadLine(), out double a))
        {
            Console.WriteLine("Por favor, digite um valor válido");
            return;
        }
        if (a == 0)
        {
            Console.WriteLine("Se o valor de A é igual a 0, a equação não é de segundo grau. \n Programa encerrado!");
            return;
        }
        Console.WriteLine("Digite o valor de b:");
        if (!double.TryParse(Console.ReadLine(), out double b))
        {
            Console.WriteLine("Por favor, digite um valor válido");
            return;
        }        
        Console.WriteLine("Digite o valor de c:");
        if (!double.TryParse(Console.ReadLine(), out double c))
        {
            Console.WriteLine("Por favor, digite um valor válido");
            return;
        }
        
        double delta = b * b - 4 * a * c;
        if (delta < 0)
        {
            Console.WriteLine("A equação não possui raízes reais, pois o delta é negativo. \n Programa encerrado!");
        } else if (delta == 0)
        {
            double x = - b / (2 * a);
            Console.WriteLine($"A equação possui apenas uma raíz real, pois o delta é igual a 0. \n X = {x}");
        }
        else
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
            Console.WriteLine($"\nA equação possui duas raízes reais, pois o delta é positivo. \nX1 = {x1:F2} \nX2 = {x2:F2}");
        }
    }
    
    //15. Faça um Programa que peça os 3 lados de um triângulo. O programa deverá informar se os valores podem ser um triângulo.
    //    Indique, caso os lados formem um triângulo, se o mesmo é: equilátero, isósceles ou escaleno.
    //    Dicas: três lados formam um triângulo quando a soma de quaisquer dois lados, for maior que o terceiro;
    //    triângulo Equilátero: três lados iguais; triângulo Isósceles: quaisquer dois lados iguais; triângulo Escaleno: três lados diferentes.
    static void Exercicio15()
    {
        Console.WriteLine("***** IDENTIFICAÇÃO E CLASSIFICAÇÃO DE UM TRIÂNGULO *****");
        Console.WriteLine("Digite o primeiro lado do triangulo:");
        if (!int.TryParse(Console.ReadLine(), out int lado1))
        {
            Console.WriteLine("Por favor, digite um valor válido");
            return;
        }        
        Console.WriteLine("Digite o segundo lado do triangulo:");
        if (!int.TryParse(Console.ReadLine(), out int lado2))
        {
            Console.WriteLine("Por favor, digite um valor válido");
            return;
        }        
        Console.WriteLine("Digite o terceiro lado do triangulo:");
        if (!int.TryParse(Console.ReadLine(), out int lado3))
        {
            Console.WriteLine("Por favor, digite um valor válido");
            return;
        }

        if ((lado1 + lado2 > lado3) && (lado2 + lado3 > lado1) && (lado1 + lado3 > lado2))
        {
            Console.WriteLine("\nOs valores digitados formam um triangulo!");
            if (lado1 == lado2 && lado1 == lado3)
            {
                Console.WriteLine("O triângulo é classificado como equilátero, pois tem todos os lados iguais.");
            }
            else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
            {
                Console.WriteLine("O triângulo é classificado como isósceles, pois tem dois lados iguais.");
            }
            else
            {
                Console.WriteLine("O triângulo é classificado como escaleno, pois tem todos os lados diferentes.");
            }
        }
        else
        {
            Console.WriteLine("\nOs valores digitados NÃO podem formar um triângulo.");
        }
    }
    
    //14. Faça um programa que lê as duas notas parciais obtidas por um aluno numa disciplina ao longo de um semestre, e calcule a sua média.
    //    A atribuição de conceitos obedece à tabela abaixo:
    //    Média de Aproveitamento Conceito: Entre 9.0 e 10.0 - A
    //                                      Entre 7.5 e 9.0  - B
    //                                      Entre 6.0 e 7.5  - C
    //                                      Entre 4.0 e 6.0  - D
    //                                      Entre 4.0 e zero - E
    //    O algoritmo deve mostrar na tela as notas, a média, o conceito correspondente e a mensagem “APROVADO” se o conceito for A, B ou C ou “REPROVADO” se o conceito for D ou E.
    static void Exercicio14()
    {
        Console.WriteLine("***** CALCULO DE MÉDIAS DO SEMESTRE - DISCIPLINA X *****");
        Console.WriteLine("Digite a primeira nota do aluno:");
        if (!double.TryParse(Console.ReadLine(), out double nota1))
        {
            Console.WriteLine("Por favor, digite uma nota válida");
            return;
        }        
        Console.WriteLine("Digite a segunda nota do aluno:");
        if (!double.TryParse(Console.ReadLine(), out double nota2))
        {
            Console.WriteLine("Por favor, digite uma nota válida");
            return;
        }          
        
        double media = (nota1 + nota2) / 2;
        string conceito = "";

        if (media >= 9.0)
        {
            conceito = "A";
        }
        else if (media >= 7.5)
        {
            conceito = "B";
        }
        else if (media >= 6.0)
        {
            conceito = "C";
        }
        else if (media >= 4.0)
        {
            conceito = "D";
        }
        else
        {
            conceito = "E";
        }

        Console.WriteLine($"A média do aluno é {media}, com conceito de aproveitamento {conceito}");
        if (conceito == "D" || conceito == "E")
        {
            Console.WriteLine("Situação final: REPROVADO");
        }
        else
        {
            Console.WriteLine("Situação final: APROVADO");
        }
    }
    
    // 13. Faça um Programa que leia um número e exiba o dia correspondente da semana. (1- domingo, 2- segunda, etc.), se digitar outro valor deve aparecer valor inválido.
    static void Exercicio13()
    {
        Console.WriteLine("Digite um número para obter o dia da semana correspondente: ");
        if (!int.TryParse(Console.ReadLine(), out int dia))
        {
            Console.WriteLine("Por favor, digite um número inteiro válido para obter o dia.");
            return;
        }

        if (dia == 1)
        {
            Console.WriteLine("Dia 1 - Domingo");
        }
        else if (dia == 2)
        {
            Console.WriteLine("Dia 2 - Segunda-feira");
        }
        else if (dia == 3)
        {
            Console.WriteLine("Dia 3 - Terça-feira");
        }
        else if (dia == 4)
        {
            Console.WriteLine("Dia 4 - Quarta-feira");
        }
        else if (dia == 5)
        {
            Console.WriteLine("Dia 5 - Quinta-feira");
        }
        else if (dia == 6)
        {
            Console.WriteLine("Dia 6 - Sexta-feira");
        }
        else if (dia == 7)
        {
            Console.WriteLine("Dia 7 - Sábado");
        }
        else
        {
            Console.WriteLine("Número inválido");
        }
        // O uso de switch seria mais limpo e eficiente aqui, mas a estrutura if/else foi mantida devido ao objetivo da prática dessa estrutura para os exercícios propostos
    }
    
    //12. Faça um programa para o cálculo de uma folha de pagamento, sabendo que os descontos são do Imposto de Renda, que depende do salário bruto
    //    (conforme tabela abaixo) e 3% para o Sindicato, e que o FGTS corresponde a 11% do Salário Bruto, mas não é descontado (é a empresa que deposita).
    //    O Salário Líquido corresponde ao Salário Bruto menos os descontos. O programa deverá pedir ao utilizador o valor da sua hora e a quantidade de horas trabalhadas no mês.
    //    Desconto do IR: Salário Bruto até 900 (inclusive) - isento
    //                    Salário Bruto até 1500 (inclusive) - desconto de 5%
    //                    Salário Bruto até 2500 (inclusive) - desconto de 10%
    //                    Salário Bruto acima de 2500 - desconto de 20%
    //    Imprima na tela as informações, dispostas conforme o exemplo abaixo. No exemplo o valor da hora é 5 e a quantidade de hora é 220.
    //                    Salário Bruto: (5 * 220) : R$1100,00
    //                    (-) IR (5%) : R$55,00
    //                    (-) INSS (10%) : R$110,00
    //                    FGTS (11%) : R$121,00
    //                    Total de descontos: R$165,00
    //                    Salário Líquido: R$935,00
    static void Exercicio12()
    {
        Console.WriteLine("***** CÁLCULO DE SALÁRIO *****");
        Console.WriteLine("Digite o número de horas trabalhadas no mês: ");
        if (!int.TryParse(Console.ReadLine(), out int horas))
        {
            Console.WriteLine("Por favor, digite um número inteiro válido para as horas.");
            return;
        }
        Console.WriteLine("Digite o valor que você recebe por hora trabalhada: ");
        if (!double.TryParse(Console.ReadLine(), out double valorHora))
        {
            Console.WriteLine("Por favor, digite um valor numérico válido.");
            return;
        }
        
        double salarioBruto = horas * valorHora;
        
        int ir = 0;

        if (salarioBruto <= 900)
        {
            ir = 0;
        }
        else if (salarioBruto <= 1500)
        {
            ir = 5;
        }
        else if (salarioBruto <= 2500)
        {
            ir = 10;
        }
        else
        {
            ir = 20;
        }
        
        double descontoIr = (salarioBruto * ir)/100;
        double descontoSindicato = salarioBruto * 0.03;
        double totalDescontos = descontoIr + descontoSindicato;
        double fgts = salarioBruto * 0.11;
        double salarioLiquido = salarioBruto - totalDescontos;
        
        Console.WriteLine($"\nSALÁRIO BRUTO: {salarioBruto:C}");
        Console.WriteLine("***DESCONTOS***");
        Console.WriteLine($"Desconto IR ({ir}%): {descontoIr:C}");
        Console.WriteLine($"Desconto Sindicato (3%): {descontoSindicato:C}");
        Console.WriteLine($"Total de descontos: {totalDescontos:C}");
        Console.WriteLine($"\n***FGTS*** (11%): {fgts:C}");
        Console.WriteLine($"\nSALÁRIO LÍQUIDO: {salarioLiquido:C}");
    }
    
    //11. As Organizações Tabajara resolveram dar um aumento de salário aos seus colaboradores e contrataram você para desenvolver o programa que calculará os reajustes.
    //    Faça um programa que recebe o salário de um colaborador e o reajuste segundo o seguinte critério, baseado no salário atual:
    //    - Salários até R$280,00 (incluindo): de 20%;
    //    - Salários entre R$280,00 e R$700,00: aumento de 15%;
    //    - Salários entre R$700,00 e R$1500,00: aumento de 10%;
    //    - Salários de R$1500,00 em diante: aumento de 5%;
    //    Após o aumento ser realizado, informe na tela: o salário antes do reajuste, o percentual de aumento aplicado, o valor do aumento e o novo salário (após o aumento)
    static void Exercicio11()
    {
        Console.WriteLine("Digite o valor do salário a ser reajustado: ");
        double salario = double.Parse(Console.ReadLine());
        
        int porcentagem = 0;

        if (salario <= 280)
        {
            porcentagem = 20;
        }
        else if (salario <= 700)
        {
            porcentagem = 15;
        }
        else if (salario <= 1500)
        {
            porcentagem = 10;
        }
        else
        {
            porcentagem = 5;
        }
        
        double reajuste = salario * (porcentagem/100.0);
        double novoSalario =  salario + reajuste;
        
        Console.WriteLine($"Salário antes do reajuste: {salario:C}");
        Console.WriteLine($"Percentual de aumento aplicado: {porcentagem}%");
        Console.WriteLine($"Valor do aumento: {reajuste:C}");
        Console.WriteLine($"Novo salário, após o aumento: {novoSalario:C}");
    }
    
    //10. Faça um Programa que pergunte em que turno você estuda. Peça para digitar M-matutino ou V-Vespertino ou N- Noturno.
    //   Imprima a mensagem "Bom Dia!", "Boa Tarde!" ou "Boa Noite!" ou "Valor Inválido!", conforme o caso.
    static void Exercicio10()
    {
        Console.WriteLine("Em qual turno você estuda?");
        Console.WriteLine("Digite a letra desejada: \n(M) para Matutino \n(V) para Vespertino \n(N) para Noturno");
        string turno = Console.ReadLine().ToUpper();

        if (turno == "M")
        {
            Console.WriteLine("Bom dia, seja bem-vindo!");
        }
        else if (turno == "V")
        {
            Console.WriteLine("Boa tarde, seja bem-vindo!");
        }
        else if (turno == "N")
        {
            Console.WriteLine("Boa noite, seja bem-vindo!");
        }
        else
        {
            Console.WriteLine("Letra inválida!");
        }
        //Este exercício também poderia ser resolvido com o switch
    }
    
    //9. Faça um Programa que leia três números e mostre-os em ordem decrescente.
    static void Exercicio9()
    {
        Console.WriteLine("Digite o primeiro número : ");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o segundo número: ");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o terceiro número: ");
        int num3 = int.Parse(Console.ReadLine());

        if (num1 >= num2 && num1 >= num3)
        {
            if (num2 >= num3)
            {
                Console.WriteLine($"A ordem decrescente dos números é: {num1}, {num2}, {num3}");
            }
            else
            {
                Console.WriteLine($"A ordem decrescente dos números é: {num1}, {num3}, {num2}");

            }
        }
        else if (num2 >= num1 && num2 >= num3)
        {
            if (num1 >= num3)
            {
                Console.WriteLine($"A ordem decrescente dos números é: {num2}, {num1}, {num3}");
            }
            else
            {
                Console.WriteLine($"A ordem decrescente dos números é: {num2}, {num3}, {num1}");

            }
        }
        else
        {
            if (num1 >= num2)
            {
                Console.WriteLine($"A ordem decrescente dos números é: {num3}, {num1}, {num2}");
            }
            else
            {
                Console.WriteLine($"A ordem decrescente dos números é: {num3}, {num2}, {num1}");

            }
        }
    }

    //8. Faça um programa que pergunte o preço de três produtos e informe qual produto você deve comprar, sabendo que a decisão é sempre pelo mais barato.
    static void Exercicio8()
    {
        Console.WriteLine("Digite o preço do produto 1: ");
        double preco1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite o preço do produto 2: ");
        double preco2 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite o preço do produto 3: ");
        double preco3 = double.Parse(Console.ReadLine());
        
        if (preco1 <= preco2 && preco1 <= preco3)
        {
            Console.WriteLine($"O produto a ser comprado é o produto 1, com menor preço de todos, custando R${preco1:C}");
        } 
        else if (preco2 <= preco1 && preco2 <= preco3)
        {
            Console.WriteLine($"O produto a ser comprado é o produto 2, com menor preço de todos, custando R${preco2:C}");
        } 
        else
        {
            Console.WriteLine($"O produto a ser comprado é o produto 3, com menor preço de todos, custando R${preco3:C}");
        }
    }

    //7. Faça um Programa que leia três números e mostre o maior e o menor deles.
    static void Exercicio7()
    {
        Console.WriteLine("Digite o primeiro número : ");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o segundo número: ");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o terceiro número: ");
        int num3 = int.Parse(Console.ReadLine());
        
        int maior;
        int menor;
        
        //Encontrar o maior
        if (num1 >= num2 && num1 >= num3)
        {
            maior = num1;
        } 
        else if (num2 >= num1 && num2 >= num3)
        {
            maior = num2;
        } 
        else
        {
            maior = num3;
        }
        
        //Encontrar o menor
        if (num1 <= num2 && num1 <= num3)
        {
            menor = num1;
        } 
        else if (num2 <= num1 && num2 <= num3)
        {
            menor = num2;
        } 
        else
        {
            menor = num3;
        }
        
        //Mostrar resultados
        Console.WriteLine($"O maior número dentre os digitados é o {maior}");
        Console.WriteLine($"O menor número dentre os digitados é o {menor}");
    }

    //6. Faça um Programa que leia três números e mostre o maior deles.
    static void Exercicio6()
    {
        Console.WriteLine("Digite o primeiro número : ");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o segundo número: ");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o terceiro número: ");
        int num3 = int.Parse(Console.ReadLine());

        if (num1 >= num2 && num1 >= num3)
        {
            Console.WriteLine($"O maior número dentre os digitados é o {num1}");
        } 
        else if (num2 >= num1 && num2 >= num3)
        {
            Console.WriteLine($"O maior número dentre os digitados é o {num2}");
        } 
        else
        {
            Console.WriteLine($"O maior número dentre os digitados é o {num3}");
        }
        //Este exercício também poderia ser concluído através da criação de uma lista para adicionar os números, e posteriormente utilizando o comando .max() da lista
    }
    
    //5. Faça um programa para a leitura de duas notas parciais de um aluno. O programa deve calcular a média alcançada por aluno e apresentar:
    //   A mensagem "Aprovado com Distinção", se a média for igual a dez, a mensagem "Aprovado", se a média alcançada for maior ou igual a sete ou a mensagem "Reprovado", se a média for menor do que sete.
    static void Exercicio5()
    {
        Console.WriteLine("Digite o nome do(a) aluno(a): ");
        string nomeAluno = Console.ReadLine();
        Console.WriteLine("Digite a primeira nota: ");
        double nota1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a segunda nota: ");
        double nota2 = double.Parse(Console.ReadLine());
        
        double media = (nota1 + nota2)/2;
        Console.WriteLine($"A média do(a) aluno(a) {nomeAluno} é {media}");
        if (media == 10)
        {
            Console.WriteLine($"O(a) aluno(a) {nomeAluno} foi Aprovado com Distinção!");
        }
        else if (media >= 7)
        {
            Console.WriteLine($"O(a) aluno(a) {nomeAluno} foi Aprovado!");
        }
        else
        {
            Console.WriteLine($"O(a) aluno(a) {nomeAluno} foi Reprovado!");
        }
    }
    
    //4. Faça um Programa que verifique se uma letra digitada é vogal ou consoante.
    static void Exercicio4()
    {
        Console.WriteLine("Digite uma letra: ");
        string letra4 = Console.ReadLine().ToUpper();

        if (!char.IsLetter(letra4[0]))
        {
            Console.WriteLine("Erro: Você não digitou uma letra válida");
        }
        else if (letra4 == "A" || letra4 == "E" || letra4 == "I" || letra4 == "O" || letra4 == "U")
        {
            Console.WriteLine($"A letra digitada ({letra4}) é uma vogal");
        }
        else
        {
            Console.WriteLine($"A letra digitada ({letra4}) é uma consoante");
        }
    }
    
    //3. Faça um Programa que verifique se uma letra digitada é "F" ou "M" ou “O”. Conforme a letra escrever: F - Feminino, M - Masculino, O - Outro.
    static void Exercicio3()
    {
        Console.WriteLine("Digite uma letra: ");
        string letra3 = Console.ReadLine().ToUpper();

        if (letra3 == "M")
        {
            Console.WriteLine($"A letra digitada corresponde ao sexo M - Masculino");
        }
        else if (letra3 == "F")
        {
            Console.WriteLine($"A letra digitada corresponde ao sexo F - Feminino");
        }
        else if (letra3 == "O")
        {
            Console.WriteLine($"A letra digitada corresponde ao sexo O - Outro");

        }
        else
        {
            Console.WriteLine("Letra inválida.");
        }

        /*
        Os exercícios propostos são para prática de if/else, mas seria mais eficiente e limpo resolvê-lo com switch, conforme abaixo:
        switch (letra)
        {
            case "M": Console.WriteLine($"A letra digitada corresponde ao sexo M - Masculino"); break;
            case "F": Console.WriteLine($"A letra digitada corresponde ao sexo F - Feminino"); break;
            case "O": Console.WriteLine($"A letra digitada corresponde ao sexo O - Outro"); break;
            default: Console.WriteLine($"A letra digitada é invalida"); break;
        }
        */
    }

    //2. Faça um programa que peça um valor e mostre na tela se o valor é positivo ou negativo.
    static void Exercicio2()
    {
        Console.WriteLine("Digite um número para saber se ele é positivo ou negativo: ");
        int numero2 = int.Parse(Console.ReadLine());

        if (numero2 > 0)
        {
            Console.WriteLine($"O número {numero2} é positivo");
        }
        else if (numero2 < 0)
        {
            Console.WriteLine($"O número {numero2} é negativo");
        }
        else
        {
            Console.WriteLine("O número é zero.");
        }
    }
    
    //1. Faça um programa que peça dois números e imprima o maior deles.
    static void Exercicio1()
    {
        Console.WriteLine("Digite o primeiro número: ");
        int n1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o segundo número: ");
        int n2 = int.Parse(Console.ReadLine());
        if (n1 > n2)
        {
            Console.WriteLine($"O maior número é: {n1}");

        }
        else if (n1 < n2)
        {
            Console.WriteLine($"O maior número digitado é: {n2}");
        }
        else
        {
            Console.WriteLine("Os números digitados são iguais.");
        }
    }
}
    
    