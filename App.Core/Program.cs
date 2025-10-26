

using App.Core.Model;
using System.Text.RegularExpressions;
Console.WriteLine("digite o seu caminho do arquivo csv");
string path = Console.ReadLine();
Console.WriteLine("digite o seu caminho da pasta ListaDeCompras");
string path2 = Console.ReadLine();
//"c:\\Users\\Aluno\\Downloads\\FacilitadorDeCompraApp\\lista_de_produto_para_comprar-2.csv";
//c:\\Users\\Aluno\\Downloads\\FacilitadorDeCompraApp\\ListaDeCompras
List<ProdutoModel> produtoList = new();
try{
    StreamReader str = new StreamReader(path);
    string? line = str.ReadLine();
    while(line != null){
        line = str.ReadLine();
        ProdutoModel? produtoModel = ProdutoModel.ConvertCsvTextLineToModel(line);
        if (produtoModel != null){
            produtoList.Add(produtoModel);
        }

    }
}
catch (Exception ex){
    Console.WriteLine(ex.Message);
}
Console.WriteLine(produtoList.Count());
Dictionary<string, MercadoModel> marketdictionary = new();
//fill dic with values
foreach(ProdutoModel produto in produtoList){
    if (marketdictionary.ContainsKey(produto.MercadoNome) == false){
        marketdictionary.Add(produto.MercadoNome, new MercadoModel(){
            Nome = produto.MercadoNome
        });
    }
    MercadoModel market = marketdictionary[produto.MercadoNome];
    ProdutoModel produtoSelecionado = ComparadorProdutoMercadoModel.ProdutoComMenorPreco(produtoList, produto.Ean);
    if(produtoSelecionado.MercadoNome.Equals(market.Nome)){
        market.ProdutoList.Add(produtoSelecionado);
    }  
}
foreach(MercadoModel market in marketdictionary.Values){
    StreamWriter streamWriter = new StreamWriter($"{path2}{Regex.Replace(market.Nome,"[^A-za-z0-9]","_")}.txt");
    foreach(ProdutoModel produto in market.ProdutoList){
        streamWriter.WriteLine($"Produto: {produto.Nome} custa {produto.Preco}({produto.UnidadeDeVendas})");
        streamWriter.Flush();
    }
    streamWriter.Close();  
}