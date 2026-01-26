#pragma once

using namespace System;

namespace CppCliLib {
	public ref class Class1
	{
	public:
		// 2つの整数を加算する関数
		int Add(int a, int b);
		
		// 文字列を連結する関数
		String^ Concatenate(String^ str1, String^ str2);
	};
}
