import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.io.IOException;

public class Problema1 {
    public static void main(String[] args) throws IOException {
        BufferedReader reader = new BufferedReader(new InputStreamReader(System.in));
        
        String[][] productos = new String[10][4];
        
        for (int i = 0; i < 10; i++) {
            System.out.println("Producto " + (i + 1) + ":");
            System.out.print("Leer Código: ");
            productos[i][0] = reader.readLine();
            System.out.print("Leer Nombre: ");
            productos[i][1] = reader.readLine();
            System.out.print("Leer Precio: ");
            productos[i][2] = reader.readLine();
            System.out.print("Leer Cantidad: ");
            productos[i][3] = reader.readLine();
        }
        
        int stockTotal = 0;
        int productosAgotados = 0;
        
        int mayorStock = Integer.parseInt(productos[0][3]);
        String codigoMayor = productos[0][0];
        
        for (int i = 0; i < 10; i++) {
            int cantidad = Integer.parseInt(productos[i][3]);
            stockTotal = stockTotal + cantidad;
            
            if (cantidad == 0) {
                productosAgotados = productosAgotados + 1;
            }
            
            if (cantidad > mayorStock) {
                mayorStock = cantidad;
                codigoMayor = productos[i][0];
            }
        }
        
        System.out.println("Stock Total = " + stockTotal);
        System.out.println("Productos Agotados = " + productosAgotados);
        System.out.println("Mayor Stock = " + mayorStock);
        System.out.println("Codigo Mayor Stock = " + codigoMayor);
    }
}
