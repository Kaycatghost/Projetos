import java.util.Scanner;

public class Calculadora {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        
        double n1 = pegarNumero(scanner);
        char operacaoDesejada = pegarOperacao(scanner);
        double n2 = pegarNumero(scanner);
        double resultado = calcular(n1, n2, operacaoDesejada);
        
        
        System.out.println(n1 + " " + operacaoDesejada + " " + n2 + " = " + resultado);

        scanner.close();
    }
    
    private static double pegarNumero(Scanner scanner) {
        System.out.print("Digite um número: ");
        return scanner.nextDouble();
    }

    private static char pegarOperacao(Scanner scanner){
        System.out.println("Digite a operação desejada: ");
        System.out.println("1 - soma");
        System.out.println("2 - subtração");
        System.out.println("3 - multiplicação");
        System.out.println("4 - divisão");
        System.out.println("5 - potenciação");
        System.out.println("6 - raiz quadrada");
        
        switch (scanner.nextInt()) {
            case 1:
                return '+';
            case 2:
                return '-';
            case 3:
                return '*';
            case 4:
                return '/';
            case 5:
                return '^';
            case 6:
                return 'r';
            default:
                System.out.println("Operação inválida!");
                return ' ';
        }
    }

    private static double calcular (double n1, double n2, char operacao) {
        switch(operacao) {
            case '+':
                return n1 + n2;
            case '-':
                return n1 - n2;
            case '*':
                return n1 * n2;
            case '/':
                if (n2 != 0){
                    return n1 / n2;
                } else {
                    System.out.println("Não é possível dividir por zero!");
                    return 0;
                }   
            case '^':
                return Math.pow(n1, n2);
            case 'r':
                if (n1 < 0) {
                    System.out.println("Não é possível calcular a raiz quadrada de um número negativo!");
                    return 0;
                }
            default:
                return 0;
        }
    }
    }
    
    