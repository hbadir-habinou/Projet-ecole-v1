#ifndef FILES_UTILS_H_INCLUDED
#define FILES_UTILS_H_INCLUDED
#include <stdio.h>
#include <stdlib.h>
#include "structure.h"

int checkIfFileExists(const char *fileName);
void createCSVFile(const Classe *c);
#endif // FILES_UTILS_H_INCLUDED
