<template>
  <main id="guide">
    <section class="guide-intro"><div class="frame"><div class="eyebrow hero-kicker"><span></span>Por dentro do Atlas<span></span></div>
    <h1>Como a busca <em>funciona.</em></h1><p>Da primeira letra ao destino escolhido, acompanhe o que acontece no Elasticsearch.</p></div></section>
    <div class="guide-body frame">
      <section><h2>Como nascem as sugestões</h2><p>Cada destino entra no índice com um nome, apelidos, temas e um peso editorial. Na indexação, o Elasticsearch prepara um campo <code>completion</code> para percorrer prefixos rapidamente.</p>
        <ol class="flow"><li><small>Catálogo</small><strong>Chapada dos Veadeiros</strong><span>Entradas incluem “Chapada dos Veadeiros”, “Veadeiros” e “trilhas”.</span></li><li><small>Análise</small><strong>Letras normalizadas</strong><span>Maiúsculas viram minúsculas e acentos são simplificados. “Goiás” vira “goias”.</span></li><li><small>Índice do Elastic</small><strong>Prefixos e pesos</strong><span>As entradas ficam em uma estrutura compacta que compartilha prefixos e permite recuperar sugestões por peso.</span></li></ol>
      </section>
      <section><h2>O que acontece ao digitar “cha”</h2><p>Após 150 ms sem outra tecla, o navegador envia o texto para a API. O Elastic percorre o prefixo no índice e devolve as opções mais bem classificadas.</p>
        <ol class="flow"><li><small>Navegador</small><strong>cha<span class="caret">▏</span></strong><span>Uma nova digitação cancela a solicitação anterior.</span></li><li><small>API → Elasticsearch</small><strong>prefix = “cha”</strong><span>A API consulta o campo de sugestões e agrupa as respostas por destino.</span></li><li><small>Lista na tela</small><strong>Chapada dos Veadeiros</strong><span>Peso 98. Em seguida aparecem Diamantina (92) e dos Guimarães (72).</span></li></ol>
      </section>
      <section><h2>Como a busca completa os resultados</h2><p>Ao clicar em uma sugestão, a interface busca pelo nome escolhido. Ao pressionar Enter com texto livre, a API consulta nome, apelidos, categoria, localização e resumo. O Elasticsearch combina a relevância textual com uma busca por início de frase e usa o peso editorial para desempatar.</p></section>
      <section><h2>Onde cada parte roda</h2><ol class="flow compact"><li><small>Seu computador</small><strong>Navegador</strong><span>A interface Vue exibe as sugestões e os resultados.</span></li><li><small>Contêiner web</small><strong>API ASP.NET Core 10</strong><span>Serve a página e recebe as buscas na porta local escolhida pelo Docker.</span></li><li><small>Contêiner elastic</small><strong>Elasticsearch</strong><span>Recebe consultas pela rede do projeto e guarda o índice em um volume próprio.</span></li></ol></section>
      <div class="guide-links"><a class="primary-link" href="/?q=chapada">Experimentar a busca</a><a href="https://www.elastic.co/docs/reference/elasticsearch/rest-apis/search-suggesters#completion-suggester">Documentação da Elastic</a></div>
    </div>
  </main>
</template>
