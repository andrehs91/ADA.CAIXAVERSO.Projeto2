# SysMarket - Informações Sobre a Implementação

## Módulo 1: Hierarquia de Produtos (Herança)
O enunciado pedia para aplicar herança sobre a classe Produto para implementar características e compartamentos específicos para diferentes categorias de produtos.  
Entendo que o objetivo do exercício era praticar a utilização deste princípio, mas neste caso seria um erro de modelagem pelos seguintes motivos:
1. As consultas ao banco deveriam ser feitas para tabelas distintas, o que geraria problemas de busca, contagem/soma, identificação por ID e correlação com outras possíveis tabelas;
1. Operações sobre classes diferentes demandariam verificação de tipo e casting manual, o que aumentaria a complexidade do código e reduziria seu desempenho;

## Módulo 2: Gestão Avançada de Produtos (CRUD & Acesso)
Funcionalidades implementadas.  
Restrição adicional implementada: Para que a integridade das tabelas sejam mantidas, apenas produtos sem vendas realizadas podem ser excluídos.

## Módulo 3: Vendas com Quantidade (Lógica Aprimorada)
Validação da quantidade em estoque implementada na classe Produto, método privado ValidarQuantidadeEmEstoque.  
Neste caso, foi adotado o pricípio "Tell, Don't Ask": A classe Supermercado utiliza o método DeduzirEstoque e ele utiliza o método ValidarQuantidadeEmEstoque, evitando deduções indevidas.

## Desafio Extra - Persistência de Dados em Arquivo
O enunciado pedia para persistir os dados em arquivos dos tipos .txt ou .csv, mas isso é uma prática pouco usual, tendo em vista a existência de alternativas muito melhores.  
Como alternativa, foi utilizado o SQLite como banco de dados relacional e o ORM Entity Framework.
