using System;

namespace Infinadia
{
    [Serializable] public class CaseLibrary { public int schemaVersion; public string title; public MysteryCase[] cases; }
    [Serializable] public class MysteryCase
    {
        public string id, title, subtitle, genre, setting, hook, objective, atmosphere, ending;
        public Evidence[] evidence;
        public Theory[] theories;
        public Person[] people;
    }
    [Serializable] public class Evidence
    {
        public string id, title, place, description, clue;
        public string[] requires;
    }
    [Serializable] public class Theory
    {
        public string id, title, claim, reveal;
        public string[] requires;
    }
    [Serializable] public class Person
    {
        public string id, name, role, statement, response;
    }
}
