#include <cs50.h>
#include <stdio.h>

int main(void)
{
    int height, row, column, space;

    do
    {
        // get height from the user as an integer
        height = get_int("How high? Use only number keys: ");
    }
    // set boundries for the possible imputs
    while (height < 1 || height > 8);

    // make rows correspond to the user imput
    for (row = 0; row < height; row++)
    {
        // make the amount of spaces correspond with the number of rows minus 1
        for (space = 0; space < height - row - 1; space++)
            printf(" ");
        {
            // make columns correspond to rows, but only up to the final #
            for (column = 0; column <= row; column++)

                printf("#");
        }
        printf("\n");
    }
}