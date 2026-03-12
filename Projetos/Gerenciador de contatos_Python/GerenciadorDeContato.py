class Contacto:
    def __init__(self, nome, email, telefone):
        self.nome = nome
        self.email = email
        self.telefone = telefone

    def __str__(self):
        return f"Nome: {self.nome}\nEmail: {self.email}\nTelefone: {self.telefone}"
    
class Agenda:
    def __init__(self):
        self.contatos = []

    def adicionar_contato(self, nome, email, telefone):
        contato = Contacto(nome, email, telefone)
        self.contatos.append(contato)
        print("Contato adicionado com sucesso!")

    def remover_contato(self, nome):
        for contato in self.contatos:
            if contato.nome == nome:
                self.contatos.remove(contato)
                print("Contato removido com sucesso!")
                return
        print("Contato não encontrado.")

    def buscar_contato(self, nome):
        for contato in self.contatos:
            if contato.nome == nome:
                return contato
        return None
    
    def lista_contatos(self):
        if not self.contatos:
            print("A agenda está vazia.")
            return
        for contato in self.contatos:
            print(contato)
        
manager = Agenda()

while True:
    print("1 - Adicionar contato")
    print("2 - Remover contato")
    print("3 - Buscar contato")
    print("5 - Lista de contatos")
    print("4 - Sair")
    opcao = input("Escolha uma opção: ")

    if opcao == "1":
        nome = input("Nome: ")
        email = input("Email: ")
        telefone = input("Telefone: ")
        manager.adicionar_contato(nome, email, telefone)
    elif opcao == "2":
        nome = input("Nome: ")
        manager.remover_contato(nome)
    elif opcao == "3":
        nome = input("Nome a buscar: ")
        contato = manager.buscar_contato(nome)
        if contato:
            print(contato)
        else:
            print("Contato não encontrado.")
    elif opcao == "4":
        print("Saindo...")
        break
    elif opcao == "5":
        manager.lista_contatos()
    else:
        print("Opção inválida.")
