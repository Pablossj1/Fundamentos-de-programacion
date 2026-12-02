public class ExamenEjercicio2 {
    public static void main(String[] args) {
        char[][] matriz = new char[10][10];

        for (int i = 0; i < 10; i++) {
            for (int j = 0; j < 10; j++) {
                matriz[i][j] = ' ';
            }
        }

        matriz[0][4] = '*';
        matriz[1][3] = '*'; matriz[1][4] = '*'; matriz[1][5] = '*';
        matriz[2][2] = '*'; matriz[2][3] = '*'; matriz[2][4] = '*'; matriz[2][5] = '*'; matriz[2][6] = '*';
        matriz[3][1] = '*'; matriz[3][2] = '*'; matriz[3][3] = '*'; matriz[3][4] = '*'; matriz[3][5] = '*'; matriz[3][6] = '*'; matriz[3][7] = '*';
        matriz[4][0] = '*'; matriz[4][1] = '*'; matriz[4][2] = '*'; matriz[4][3] = '*'; matriz[4][4] = '*'; matriz[4][5] = '*'; matriz[4][6] = '*'; matriz[4][7] = '*'; matriz[4][8] = '*';

        matriz[5][4] = '*'; matriz[5][5] = '*';
        matriz[6][4] = '*'; matriz[6][5] = '*';
        matriz[7][4] = '*'; matriz[7][5] = '*';
        matriz[8][4] = '*'; matriz[8][5] = '*';

        for (int i = 0; i < 10; i++) {
            for (int j = 0; j < 10; j++) {
                System.out.print(matriz[i][j]);
            }
            System.out.println();
        }
    }
}