# Canducci.Zip — CEP e busca de endereços (versão 4.0)

[![Canducci.Zip](https://raw.githubusercontent.com/fulviocanducci/Canducci.ZipCode/master/images/base.png)](https://www.nuget.org/packages/Canducci.Zip/)

[![Version](https://img.shields.io/nuget/v/Canducci.Zip.svg?style=plastic&label=version)](https://www.nuget.org/packages/Canducci.Zip/)
[![NuGet](https://img.shields.io/nuget/dt/Canducci.Zip.svg)](https://www.nuget.org/packages/Canducci.Zip/)
[![Build and Test](https://github.com/fulviocanducci/Canducci.ZipCode/actions/workflows/dotnetcore.yml/badge.svg)](https://github.com/fulviocanducci/Canducci.ZipCode/actions/workflows/dotnetcore.yml)

Biblioteca .NET para consultar endereços por CEP ou localizar CEPs a partir de um endereço, usando o serviço ViaCEP.

## Novidades da versão 4.0

- As requisições HTTP agora usam `HttpClient` em vez de `WebRequest`.
- As consultas são assíncronas: use `FindAsync`. Os métodos síncronos `Find` foram removidos.
- `ZipCodeLoad` e `AddressCodeLoad` agora recebem um `HttpClient` no construtor. Em aplicações ASP.NET Core, as extensões de injeção de dependência continuam simples: `AddZipCode()`, `AddAddressCode()` ou `AddZipCodeAndAddressCode()`.

> **Atenção ao atualizar da versão 3.x:** o registro dos serviços em ASP.NET Core permanece praticamente igual, mas o código que instancia os serviços diretamente ou chama `Find` precisa ser atualizado. Veja os exemplos abaixo.

## Instalação

Instale o pacote principal:

```powershell
Install-Package Canducci.Zip -Version 4.0.0
```

Ou pela CLI do .NET:

```sh
dotnet add package Canducci.Zip --version 4.0.0
```

Para usar as extensões de registro de serviços em ASP.NET Core, instale também `Canducci.Zip.Mvc`:

```powershell
Install-Package Canducci.Zip.Mvc -Version 4.0.0
```

## Configuração com ASP.NET Core (recomendado)

No `Program.cs` ou no método de configuração dos serviços, registre os clientes e serviços como antes:

```csharp
using Canducci.Zip.Mvc;

builder.Services.AddZipCodeAndAddressCode();
```

Se precisar registrar apenas uma das consultas, use `AddZipCode()` ou `AddAddressCode()`. Os métodos configuram clientes HTTP e registram os serviços tipados para injeção de dependência.

Injete as interfaces no controller ou serviço da aplicação:

```csharp
using System.Threading.Tasks;
using Canducci.Zip;
using Canducci.Zip.Interfaces;
using Canducci.Zip.Models;
using Canducci.Zip.Results;
using Microsoft.AspNetCore.Mvc;

public class CepController : ControllerBase
{
	private readonly IZipCodeLoad _zipCodeLoad;
	private readonly IAddressCodeLoad _addressCodeLoad;

	public CepController(IZipCodeLoad zipCodeLoad, IAddressCodeLoad addressCodeLoad)
	{
		_zipCodeLoad = zipCodeLoad;
		_addressCodeLoad = addressCodeLoad;
	}

	[HttpGet("cep/{cep}")]
	public async Task<IActionResult> ConsultarCep(string cep)
	{
		ZipCodeResult result = await _zipCodeLoad.FindAsync(cep);
		return result.IsValid ? Ok(result.Value) : NotFound();
	}

	[HttpGet("endereco")]
	public async Task<IActionResult> ConsultarEndereco(string uf, string cidade, string logradouro)
	{
		if (!AddressCode.TryParse(uf, cidade, logradouro, out AddressCode address))
		{
			return BadRequest();
		}

		AddressCodeResult result = await _addressCodeLoad.FindAsync(address);
		return result.IsValid ? Ok(result.Value) : NotFound();
	}
}
```

O projeto de exemplo ASP.NET Core está em [WebAppTest](https://github.com/fulviocanducci/Canducci.ZipCode/tree/master/WebAppTest).

## Uso sem as extensões MVC

Ao instanciar os serviços manualmente, forneça um `HttpClient` com endereço base do ViaCEP. O serviço de consulta descarta o cliente quando seu próprio `Dispose` é chamado; mantenha o cliente dedicado a essa instância:

```csharp
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Canducci.Zip;
using Canducci.Zip.Models;
using Canducci.Zip.Results;

public async Task ConsultarAsync()
{
	using (var httpClient = new HttpClient
	{
		BaseAddress = new Uri("https://viacep.com.br")
	})
	using (var zipCodeLoad = new ZipCodeLoad(httpClient))
	{
		ZipCodeResult result = await zipCodeLoad.FindAsync("01001000");
		if (result.IsValid)
		{
			ZipCodeItem address = result.Value;
		}
	}
}
```

Em aplicações que fazem várias consultas, prefira a injeção de dependência e o `IHttpClientFactory` fornecidos pela integração ASP.NET Core, em vez de criar um novo `HttpClient` para cada chamada.

## Consulta de CEP

`FindAsync` aceita uma string ou um `ZipCode` validado. `ZipCodeResult.IsValid` indica se o serviço encontrou o CEP; os dados ficam em `ZipCodeResult.Value`.

```csharp
ZipCodeResult result = await zipCodeLoad.FindAsync("01001000");
if (result.IsValid)
{
	ZipCodeItem item = result.Value;
	// item.Zip, item.Address, item.District, item.City, item.Uf, item.Ibge,
	// item.Complement, item.Gia, item.Siafi, item.Ddd, item.Unity, item.State, item.Region
}
```

Para validar um CEP antes da consulta, use `ZipCode.TryParse` ou `ZipCode.Parse`:

```csharp
if (ZipCode.TryParse("01001000", out ZipCode zipCode))
{
	ZipCodeResult result = await zipCodeLoad.FindAsync(zipCode);
}
```

## Busca de CEP por endereço

A busca por endereço retorna uma coleção de `ZipCodeItem` em `AddressCodeResult.Value`:

```csharp
if (AddressCode.TryParse("SP", "SÃO PAULO", "AVENIDA PAULISTA", out AddressCode address))
{
	AddressCodeResult result = await addressCodeLoad.FindAsync(address);
	if (result.IsValid)
	{
		AddressCodeItem items = result.Value;
		// Cada item contém um CEP e os dados do endereço correspondente.
	}
}
```

Também é possível passar diretamente os parâmetros para `FindAsync`:

```csharp
AddressCodeResult result = await addressCodeLoad.FindAsync(
	ZipCodeUf.SP,
	"SÃO PAULO",
	"AVENIDA PAULISTA");
```

`ZipCode.Parse` e `AddressCode.Parse` lançam `ZipCodeException` ou `AddressCodeException`, respectivamente, quando os dados são inválidos. As variantes `TryParse` retornam `false` sem lançar essas exceções para entradas inválidas. Falhas HTTP são reportadas como `HttpRequestException`.

## Unidades Federativas

A lista de UFs também pode ser obtida sem criar uma instância de serviço:

```csharp
using System.Collections.Generic;
using Canducci.Zip.Extensions;

IDictionary<string, string> ufs = ZipCodeUfExtension.ToList();
```

O enum `ZipCodeUf` contém as siglas dos estados brasileiros e do Distrito Federal.

## Compatibilidade e pacotes

A versão 4.0 dos pacotes principais e MVC é `4.0.0`. Os projetos oferecem destinos `netstandard2.0`, `netstandard2.1`, `net8.0`, `net9.0` e `net10.0`.

- `Canducci.Zip`: modelos, validação e consultas de CEP/endereço.
- `Canducci.Zip.Mvc`: integração de injeção de dependência com `IHttpClientFactory` para ASP.NET Core.
