import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.io.IOException;

public class Problema2 {

    public static void main(String[] args) throws IOException {
        BufferedReader reader = new BufferedReader(new InputStreamReader(System.in));
        
        String[] opciones = {
            "Productos",
            "Punto de Venta",
            "Inventario",
            "Ventas",
            "Salida"
        };
        
        int opcion = 0;
        
        do {
            MostrarMenu(opciones);
            
            String entrada = leerDato(reader, "Seleccione una opción: ");
            
            if (entrada == null || entrada.trim().isEmpty()) {
                System.out.println("Error: La opción no puede estar vacía.\n");
                continue;
            }
            
            try {
                opcion = Integer.parseInt(entrada.trim());
                if (opcion < 1 || opcion > 5) {
                    System.out.println("Error: Opción fuera de rango (1 al 5).\n");
                    continue;
                }
            } catch (NumberFormatException e) {
                System.out.println("Error: Debe ingresar un valor numérico válido.\n");
                opcion = 0;
                continue;
            }
            
            switch (opcion) {
                case 1:
                    System.out.println("Menu Productos\n");
                    break;
                case 2:
                    System.out.println("Menu Punto de Venta\n");
                    break;
                case 3:
                    System.out.println("Menu Inventario\n");
                    break;
                case 4:
                    System.out.println("Menu Ventas\n");
                    break;
                case 5:
                    System.out.println("Salida del Sistema\n");
                    break;
            }
            
        } while (opcion != 5);
    }

    public static void MostrarMenu(String[] opciones) {
        System.out.println("=======================");
        System.out.println("TIENDA DE ABARROTES LA PEQUEÑA");
        for (int i = 0; i < opciones.length; i++) {
            System.out.println((i + 1) + ". " + opciones[i]);
        }
        System.out.println("=======================");
    }

    public static String leerDato(BufferedReader reader, String mensaje) throws IOException {
        System.out.print(mensaje);
        return reader.readLine();
    }
}