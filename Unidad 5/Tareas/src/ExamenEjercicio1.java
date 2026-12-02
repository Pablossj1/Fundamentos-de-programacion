import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.io.IOException;

public class ExamenEjercicio1 {
    public static void main(String[] args) throws IOException {
        BufferedReader entrada = new BufferedReader(new InputStreamReader(System.in));
        int[][] A = new int[6][6];

        System.out.println("Ingresa los valores para la matriz 6x6:");
        for (int i = 0; i < 6; i++) {
            for (int j = 0; j < 6; j++) {
                System.out.print("A[" + i + "][" + j + "] = ");
                A[i][j] = Integer.parseInt(entrada.readLine());
            }
        }

        int sumaPrincipal = 0;
        int sumaSecundaria = 0;
        int mayor = A[0][0];
        int filaMayor = 0;
        int columnaMayor = 0;

        for (int i = 0; i < 6; i++) {
            int sumaFila = 0;
            for (int j = 0; j < 6; j++) {
                sumaFila += A[i][j];
                
                if (A[i][j] > mayor) {
                    mayor = A[i][j];
                    filaMayor = i;
                    columnaMayor = j;
                }
            }
            System.out.println("SUMA FILA " + (i + 1) + " = " + sumaFila);
        }

        for (int i = 0; i < 6; i++) {
            for (int j = 0; j < 6; j++) {
                if (i == j) {
                    sumaPrincipal += A[i][j];
                }
                if ((i + j) == 5) {
                    sumaSecundaria += A[i][j];
                }
            }
        }

        for (int j = 0; j < 6; j++) {
            int sumaColumna = 0;
            for (int i = 0; i < 6; i++) {
                sumaColumna += A[i][j];
            }
            System.out.println("SUMA COLUMNA " + (j + 1) + " = " + sumaColumna);
        }

        System.out.println("DIAGONAL PRINCIPAL = " + sumaPrincipal);
        System.out.println("DIAGONAL SECUNDARIA = " + sumaSecundaria);
        System.out.println("MAYOR = " + mayor);
        System.out.println("POSICION = (" + filaMayor + ", " + columnaMayor + ")");
    }
}