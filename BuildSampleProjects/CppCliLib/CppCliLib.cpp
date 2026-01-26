#include "pch.h"

#include "CppCliLib.h"

namespace CppCliLib {
	int Class1::Add(int a, int b)
	{
		return a + b;
	}

	String^ Class1::Concatenate(String^ str1, String^ str2)
	{
		return str1 + str2;
	}
}

