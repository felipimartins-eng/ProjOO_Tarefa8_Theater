﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarefa6
{
    // diferentemente do projeto anterior, essa versão possui Observers e Subjects com template methods que
    // ministram a impressão da mensagem

    // Template Methods do Subjects: Subjects.SetData
    // Isso permite que o usuário decida se o Subject imediatamente notifique (ou não) os Observers

    // Template Methods do Observer: Observer.storeData, Observer.getText
    // Método que executa os template methods: Observer.update

    // Um novo metodo 'storeData' foi criado em Observer. Esse metodo permite que newData seja lido e armazenado da forma que o usuário quiser.
    // Por exemplo, newData em Celsius pode ser convertido para Kelvin & Fahrenheit, e então armazenado em data
    public abstract class Subject
    {
        protected float data = 0f;
        protected List<Observer> inscritos = new List<Observer>();
        public abstract void addObserver(Observer newObs);
        public abstract void notifyObservers();
        public abstract void SetData(float newData);
        public float GetData() => data;
    }
    public abstract class Observer {
        protected float data;
        public abstract string getText(float newData);
        public abstract void storeData(float newData);
        public void update(float newData)
        {
            storeData(newData);
            var newText = getText(newData);
            Console.WriteLine(newText);
        }
    }

    public class NodoPCD : Subject
    {
        public NodoPCD(float newData)
        {
            data = newData;
        }
        public override void addObserver(Observer newObs)
        {
            inscritos.Add(newObs);
        }
        public override void notifyObservers()
        {
            foreach (Observer myObs in inscritos)
            {
                myObs.update(data);
            }
        }
        public override void SetData(float newData)
        {
            this.data = newData;
        }
    }

    public class ObserverCelsius : Observer
    {
        private string nomeTermometro;
        public ObserverCelsius(string nome)
        {
            this.nomeTermometro = nome;
        }
        public override string getText(float newData)
        {
            return $"{newData} Celcius - {nomeTermometro}";
        }

        public override void storeData(float newData)
        {
            this.data = newData;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<NodoPCD> nodos = new List<NodoPCD>();
            List<ObserverCelsius> leitores = new List<ObserverCelsius>(); // lista de Observer que aceite qualquer observer-termometro, seja em Celsius, Kelvin ou Fahrenheit
            var stateList = new List<string> // pedi pra uma IA listar um por um
            {
                "Acre",
                "Alagoas",
                "Amapá",
                "Amazonas",
                "Bahia",
                "Ceará",
                "Distrito Federal",
                "Espírito Santo",
                "Goiás",
                "Maranhão",
                "Mato Grosso",
                "Mato Grosso do Sul",
                "Minas Gerais",
                "Pará",
                "Paraíba",
                "Paraná",
                "Pernambuco",
                "Piauí",
                "Rio de Janeiro",
                "Rio Grande do Norte",
                "Rio Grande do Sul",
                "Rondônia",
                "Roraima",
                "Santa Catarina",
                "São Paulo",
                "Sergipe",
                "Tocantins"
            };

            var temp = 0f;
            foreach (string stateName in stateList) // poderia ser um laco numerico
            {
                var myNode = new NodoPCD(temp);
                nodos.Add(myNode);
                temp += 1f;
            }


            foreach (string stateName in stateList)
            {
                var myObs = new ObserverCelsius(stateName);
                leitores.Add(myObs);
            }


            foreach (NodoPCD myNode in nodos)
            {
                myNode.SetData(myNode.GetData() + 1f);
                foreach (ObserverCelsius myObs in leitores)
                {
                    myNode.addObserver(myObs);
                }
                myNode.notifyObservers();
            }


        }
    }
}