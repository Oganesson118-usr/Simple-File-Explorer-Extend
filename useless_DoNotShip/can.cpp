#include <iostream>
#include <limits>

int main() {
    std::cout << "This is an useless file" << std::endl;
    
    std::cout << "Press Enter to exit...";
    // 等待用户输入并按下回车
    std::cin.ignore(std::numeric_limits<std::streamsize>::max(), '\n');
    
    return 0;
}
