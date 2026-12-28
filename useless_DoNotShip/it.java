import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        System.out.println("This is an useless file");
        
        Scanner scanner = new Scanner(System.in);
        System.out.print("Press Enter to exit...");
        scanner.nextLine(); // 等待用户按下回车键
        scanner.close();
    }
}
