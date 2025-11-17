function gerarCalendario(dataSelecionada) {

    const data = new Date(dataSelecionada + 'T12:00:00');

    const ano = data.getFullYear();
    const mes = data.getMonth();
    const diaSelecionado = data.getDate();

    const nomesDosMeses = ["JANEIRO", "FEVEREIRO", "MARÇO", "ABRIL", "MAIO", "JUNHO", "JULHO", "AGOSTO", "SETEMBRO", "OUTUBRO", "NOVEMBRO", "DEZEMBRO"];
    document.getElementById('mes-display').textContent = nomesDosMeses[mes];
    document.getElementById('ano-display').textContent = ano;

    const gridDias = document.getElementById('dias-grid');
    gridDias.innerHTML = '';

    const primeiroDiaDoMes = new Date(ano, mes, 1, 12).getDay();
    const ultimoDiaDoMes = new Date(ano, mes + 1, 0, 12).getDate();

    for (let i = 0; i < primeiroDiaDoMes; i++) {
        const li = document.createElement('li');
        li.classList.add('fora');
        gridDias.appendChild(li);
    }

    for (let dia = 1; dia <= ultimoDiaDoMes; dia++) {
        const li = document.createElement('li');
        li.textContent = dia;

        // 💡 LÓGICA CORRIGIDA: Aplica a classe 'selecionado' se o dia do loop for o dia selecionado
        if (dia === diaSelecionado) {

            // Verifica se o mês que estamos gerando É o mês da data selecionada.
            // Isso evita selecionar o dia '1' se estivermos em outro mês (Ex: gerar DEZ quando a data é 17/NOV)
            if (mes === new Date(dataSelecionada + 'T12:00:00').getMonth()) {
                li.classList.add('selecionado');
            }
        }

        // 💡 Opcional: Adicionar classe 'hoje' para o dia de hoje (data do sistema)
        const hoje = new Date();
        if (ano === hoje.getFullYear() && mes === hoje.getMonth() && dia === hoje.getDate()) {
            li.classList.add('hoje');
        }

        li.addEventListener('click', () => {

        li.addEventListener('click', () => {
            const novoMes = String(mes + 1).padStart(2, '0');
            const novoDia = String(dia).padStart(2, '0');
            const novaData = `${ano}-${novoMes}-${novoDia}`;

            document.getElementById('data-input').value = novaData;
            gerarCalendario(novaData);
        });

        gridDias.appendChild(li);
    }
}