/* ===============================
   SERVIÇOS JR ENGENHARIA – REFINADO
================================ */

/* HERO */
.servicos-hero {
    background: linear-gradient(rgba(2,62,138,0.85), rgba(2,62,138,0.85)),
        url("https://images.unsplash.com/photo-1504307651254-35680f356dfd") center/cover;
    padding: 90px 20px;
    text-align: center;
    color: #fff;
}

.servicos-hero h2 {
    font-size: 2.4rem;
    margin-bottom: 12px;
}

.servicos-hero p {
    font-size: 1.05rem;
    max-width: 750px;
    margin: 0 auto;
}

/* FRASE */
.frase-obras {
    background: #f5f7fa;
    padding: 40px 20px;
    text-align: center;
    font-size: 1.2rem;
    font-style: italic;
    color: #023e8a;
}

/* CONTEÚDO */
.servicos-conteudo {
    max-width: 1100px;
    margin: 70px auto;
    padding: 0 20px;
}

.servico-item {
    display: flex;
    align-items: center;
    gap: 35px;
    margin-bottom: 60px;
}

.servico-item.reverse {
    flex-direction: row-reverse;
}

.servico-item img {
    width: 45%;
    height: 260px;
    object-fit: cover;
    border-radius: 10px;
    box-shadow: 0 10px 25px rgba(0,0,0,0.12);
}

.servico-info {
    width: 55%;
}

.servico-info h3 {
    font-size: 1.6rem;
    color: #023e8a;
    margin-bottom: 12px;
}

.servico-info p {
    font-size: 0.95rem;
    color: #444;
    line-height: 1.7;
}

/* INDICADORES */
.servicos-diferenciais {
    background: #023e8a;
    color: #fff;
    display: flex;
    justify-content: center;
    gap: 70px;
    padding: 55px 20px;
    text-align: center;
}

.servicos-diferenciais h4 {
    font-size: 2.1rem;
}

.servicos-diferenciais p {
    font-size: 0.95rem;
}

/* RESPONSIVO */
@media (max-width: 900px) {
    .servico-item,
    .servico-item.reverse {
        flex-direction: column;
    }

    .servico-item img {
        width: 100%;
        height: 230px;
    }

    .servico-info {
        width: 100%;
    }

    .servicos-hero h2 {
        font-size: 2rem;
    }

    .servicos-diferenciais {
        flex-direction: column;
        gap: 25px;
    }
}
