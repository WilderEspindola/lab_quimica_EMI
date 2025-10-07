using System.Collections.Generic;
using UnityEngine;

public class ReactionManager : MonoBehaviour
{
    public static ReactionManager Instance { get; private set; }

    [System.Serializable]
    public class SerializableCompound
    {
        public string formula; // Ej: "H2O" (sin subíndices Unicode)
        public List<AtomCount> composition;
    }

    [System.Serializable]
    public struct AtomCount
    {
        public string atom;  // Ej: "H", "O", "Zn"
        public int count;
    }

    [System.Serializable]
    public class SerializableChemicalEquation
    {
        public List<SerializableCompound> reactants;
        public List<SerializableCompound> products;
        public string reactionType; // "combinacion", "descomposicion", "desplazamiento"
        public string difficulty;
    }

    public List<SerializableChemicalEquation> allReactions = new List<SerializableChemicalEquation>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        InitializeDefaultReactions();
    }

    private void InitializeDefaultReactions()
    {
        // ECUACIONES DE COMBINACIÓN (15) - CON SUBÍNDICES TMP

        // 1. Na + Cl₂ + O₂ → NaClO
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Na", composition = new List<AtomCount> { new AtomCount { atom = "Na", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "Cl₂", composition = new List<AtomCount> { new AtomCount { atom = "Cl", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "NaClO", composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "Cl", count = 1 },
                new AtomCount { atom = "O", count = 1 } } })
        },
            reactionType = "combinacion",
            difficulty = "Básica"
        });

        // 2. Ca + S + O₂ → CaSO₃
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Ca", composition = new List<AtomCount> { new AtomCount { atom = "Ca", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "S", composition = new List<AtomCount> { new AtomCount { atom = "S", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "CaSO₃", composition = new List<AtomCount> {
                new AtomCount { atom = "Ca", count = 1 },
                new AtomCount { atom = "S", count = 1 },
                new AtomCount { atom = "O", count = 3 } } })
        },
            reactionType = "combinacion",
            difficulty = "Básica"
        });

        // 3. H₂ + N₂ + O₂ → NH₄NO₃
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "H₂", composition = new List<AtomCount> { new AtomCount { atom = "H", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "N₂", composition = new List<AtomCount> { new AtomCount { atom = "N", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "NH₄NO₃", composition = new List<AtomCount> {
                new AtomCount { atom = "N", count = 2 },
                new AtomCount { atom = "H", count = 4 },
                new AtomCount { atom = "O", count = 3 } } })
        },
            reactionType = "combinacion",
            difficulty = "Básica"
        });

        // 4. K + S + O₂ → K₂SO₄
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "K", composition = new List<AtomCount> { new AtomCount { atom = "K", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "S", composition = new List<AtomCount> { new AtomCount { atom = "S", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "K₂SO₄", composition = new List<AtomCount> {
                new AtomCount { atom = "K", count = 2 },
                new AtomCount { atom = "S", count = 1 },
                new AtomCount { atom = "O", count = 4 } } })
        },
            reactionType = "combinacion",
            difficulty = "Básica"
        });

        // 5. Mg + N₂ + O₂ → Mg(NO₂)₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Mg", composition = new List<AtomCount> { new AtomCount { atom = "Mg", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "N₂", composition = new List<AtomCount> { new AtomCount { atom = "N", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Mg(NO₂)₂", composition = new List<AtomCount> {
                new AtomCount { atom = "Mg", count = 1 },
                new AtomCount { atom = "N", count = 2 },
                new AtomCount { atom = "O", count = 4 } } })
        },
            reactionType = "combinacion",
            difficulty = "Básica"
        });

        // 6. Fe + Cl₂ + O₂ → Fe(ClO₃)₃
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Fe", composition = new List<AtomCount> { new AtomCount { atom = "Fe", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "Cl₂", composition = new List<AtomCount> { new AtomCount { atom = "Cl", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Fe(ClO₃)₃", composition = new List<AtomCount> {
                new AtomCount { atom = "Fe", count = 1 },
                new AtomCount { atom = "Cl", count = 3 },
                new AtomCount { atom = "O", count = 9 } } })
        },
            reactionType = "combinacion",
            difficulty = "Intermedia"
        });

        // 7. Al + S + O₂ → Al₂(SO₄)₃
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Al", composition = new List<AtomCount> { new AtomCount { atom = "Al", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "S", composition = new List<AtomCount> { new AtomCount { atom = "S", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Al₂(SO₄)₃", composition = new List<AtomCount> {
                new AtomCount { atom = "Al", count = 2 },
                new AtomCount { atom = "S", count = 3 },
                new AtomCount { atom = "O", count = 12 } } })
        },
            reactionType = "combinacion",
            difficulty = "Intermedia"
        });

        // 8. Cu + Cl₂ + O₂ → Cu(ClO₄)₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Cu", composition = new List<AtomCount> { new AtomCount { atom = "Cu", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "Cl₂", composition = new List<AtomCount> { new AtomCount { atom = "Cl", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Cu(ClO₄)₂", composition = new List<AtomCount> {
                new AtomCount { atom = "Cu", count = 1 },
                new AtomCount { atom = "Cl", count = 2 },
                new AtomCount { atom = "O", count = 8 } } })
        },
            reactionType = "combinacion",
            difficulty = "Intermedia"
        });

        // 9. Zn + S + O₂ → ZnSO₄
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Zn", composition = new List<AtomCount> { new AtomCount { atom = "Zn", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "S", composition = new List<AtomCount> { new AtomCount { atom = "S", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "ZnSO₄", composition = new List<AtomCount> {
                new AtomCount { atom = "Zn", count = 1 },
                new AtomCount { atom = "S", count = 1 },
                new AtomCount { atom = "O", count = 4 } } })
        },
            reactionType = "combinacion",
            difficulty = "Intermedia"
        });

        // 10. NH₃ + CO₂ + H₂O → (NH₄)₂CO₃
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "NH₃", composition = new List<AtomCount> {
                new AtomCount { atom = "N", count = 1 },
                new AtomCount { atom = "H", count = 3 } } }),
            ProcessCompound(new SerializableCompound { formula = "CO₂", composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "H₂O", composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "(NH₄)₂CO₃", composition = new List<AtomCount> {
                new AtomCount { atom = "N", count = 2 },
                new AtomCount { atom = "H", count = 8 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 } } })
        },
            reactionType = "combinacion",
            difficulty = "Intermedia"
        });

        // 11. P₄ + Cl₂ + O₂ → POCl₃
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "P₄", composition = new List<AtomCount> { new AtomCount { atom = "P", count = 4 } } }),
            ProcessCompound(new SerializableCompound { formula = "Cl₂", composition = new List<AtomCount> { new AtomCount { atom = "Cl", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "POCl₃", composition = new List<AtomCount> {
                new AtomCount { atom = "P", count = 1 },
                new AtomCount { atom = "O", count = 1 },
                new AtomCount { atom = "Cl", count = 3 } } })
        },
            reactionType = "combinacion",
            difficulty = "Avanzada"
        });

        // 12. C + S₈ + O₂ → COS
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "C", composition = new List<AtomCount> { new AtomCount { atom = "C", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "S₈", composition = new List<AtomCount> { new AtomCount { atom = "S", count = 8 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "COS", composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 1 },
                new AtomCount { atom = "S", count = 1 } } })
        },
            reactionType = "combinacion",
            difficulty = "Avanzada"
        });

        // 13. Fe + CO + O₂ → Fe(CO)₅
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Fe", composition = new List<AtomCount> { new AtomCount { atom = "Fe", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "CO", composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Fe(CO)₅", composition = new List<AtomCount> {
                new AtomCount { atom = "Fe", count = 1 },
                new AtomCount { atom = "C", count = 5 },
                new AtomCount { atom = "O", count = 5 } } })
        },
            reactionType = "combinacion",
            difficulty = "Avanzada"
        });

        // 14. Na + CO₂ + O₂ → Na₂CO₄
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Na", composition = new List<AtomCount> { new AtomCount { atom = "Na", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "CO₂", composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "Na₂CO₄", composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 2 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 4 } } })
        },
            reactionType = "combinacion",
            difficulty = "Avanzada"
        });

        // 15. H₂ + CO + O₂ → H₂C₂O₄
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "H₂", composition = new List<AtomCount> { new AtomCount { atom = "H", count = 2 } } }),
            ProcessCompound(new SerializableCompound { formula = "CO", composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 1 } } }),
            ProcessCompound(new SerializableCompound { formula = "O₂", composition = new List<AtomCount> { new AtomCount { atom = "O", count = 2 } } })
        },
            products = new List<SerializableCompound>
        {
            ProcessCompound(new SerializableCompound { formula = "H₂C₂O₄", composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "C", count = 2 },
                new AtomCount { atom = "O", count = 4 } } })
        },
            reactionType = "combinacion",
            difficulty = "Avanzada"
        });

        // ECUACIONES DE DESCOMPOSICIÓN (15) - NUEVAS

        // 1. CaCO₃ → CaO + CO₂ + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CaCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Ca", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CaO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Ca", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Básica"
        });

        // 2. K₂CO₃ → K₂O + CO₂ + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "K₂CO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "K", count = 2 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "K₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "K", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Básica"
        });

        // 3. LiCO₃ → Li₂O + CO₂ + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "LiCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Li", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Li₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Li", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Básica"
        });

        // 4. MgCO₃ → MgO + CO₂ + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "MgCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Mg", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "MgO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Mg", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Básica"
        });

        // 5. CuCO₃ → CuO + CO₂ + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CuCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Cu", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CuO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Cu", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Intermedia"
        });

        // 6. ZnCO₃ → ZnO + CO₂ + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "ZnCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Zn", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "ZnO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Zn", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Intermedia"
        });

        // 7. FeCO₃ → FeO + CO₂ + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "FeCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Fe", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "FeO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Fe", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Intermedia"
        });

        // 8. AlCO₃ → Al₂O₃ + CO₂ + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "AlCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Al", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Al₂O₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Al", count = 2 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Intermedia"
        });

        // 9. HNO₂ → NO + H₂O + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "HNO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 1 },
                new AtomCount { atom = "N", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "NO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "N", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Intermedia"
        });

        // 10. CaCO₂ → CaO + CO₂ + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CaCO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Ca", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CaO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Ca", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Intermedia"
        });

        // 11. NaCO₃ → NaO + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "NaCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "NaO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Avanzada"
        });

        // 12. K₂Cr₂O₇ → K₂O + Cr₂O₃ + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "K₂Cr₂O₇",
            composition = new List<AtomCount> {
                new AtomCount { atom = "K", count = 2 },
                new AtomCount { atom = "Cr", count = 2 },
                new AtomCount { atom = "O", count = 7 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "K₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "K", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "Cr₂O₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Cr", count = 2 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Avanzada"
        });

        // 13. CaHO₂ → CaO + H₂O + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CaHO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Ca", count = 1 },
                new AtomCount { atom = "H", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CaO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Ca", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Intermedia"
        });

        // 14. MgHO₂ → MgO + H₂O + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "MgHO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Mg", count = 1 },
                new AtomCount { atom = "H", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "MgO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Mg", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Intermedia"
        });

        // 15. H₂O₂ → H₂O + O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "H₂O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "descomposicion",
            difficulty = "Básica"
        });

        // ECUACIONES DE DESPLAZAMIENTO (15) - NUEVAS

        // 1. Zn + HBr + O₂ → ZnBr₂ + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Zn",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Zn", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "HBr",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 1 },
                new AtomCount { atom = "Br", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "ZnBr₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Zn", count = 1 },
                new AtomCount { atom = "Br", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Básica"
        });

        // 2. Mg + H₂SO₃ + O₂ → MgSO₃ + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Mg",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Mg", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂SO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "S", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "MgSO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Mg", count = 1 },
                new AtomCount { atom = "S", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Básica"
        });

        // 3. Fe + HBr + O₂ → FeBr₂ + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Fe",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Fe", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "HBr",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 1 },
                new AtomCount { atom = "Br", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "FeBr₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Fe", count = 1 },
                new AtomCount { atom = "Br", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Básica"
        });

        // 4. Al + H₂SO₃ + O₂ → Al₂SO₃ + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Al",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Al", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂SO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "S", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Al₂SO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Al", count = 2 },
                new AtomCount { atom = "S", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Básica"
        });

        // 5. Cu + HNO₂ → CuNO₂ + NO + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Cu",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Cu", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "HNO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 1 },
                new AtomCount { atom = "N", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CuNO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Cu", count = 1 },
                new AtomCount { atom = "N", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "NO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "N", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Básica"
        });

        // 6. Na + H₂O + CO₂ → NaCO₃ + H₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Na",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "NaCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Intermedia"
        });

        // 7. Ca + H₂O + CO₂ → CaCO₃ + H₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Ca",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Ca", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CaCO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Ca", count = 1 },
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Intermedia"
        });

        // 8. K + H₂O + O₂ → KO + H₂O₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "K",
            composition = new List<AtomCount> {
                new AtomCount { atom = "K", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "KO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "K", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Intermedia"
        });

        // 9. Zn + NaOH + H₂O → NaZnO + H₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Zn",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Zn", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "NaOH",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "O", count = 1 },
                new AtomCount { atom = "H", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "NaZnO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "Zn", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Intermedia"
        });

        // 10. Fe + H₂O + O₂ → FeHO + H₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Fe",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Fe", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "FeHO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Fe", count = 1 },
                new AtomCount { atom = "H", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Intermedia"
        });

        // 11. Al + NaOH + H₂O → NaAlO + H₂
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Al",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Al", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "NaOH",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "O", count = 1 },
                new AtomCount { atom = "H", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "NaAlO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "Al", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Avanzada"
        });

        // 12. Cl₂ + NaOH → NaCl + NaClO + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Cl₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Cl", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "NaOH",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "O", count = 1 },
                new AtomCount { atom = "H", count = 1 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "NaCl",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "Cl", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "NaClO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Na", count = 1 },
                new AtomCount { atom = "Cl", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Avanzada"
        });

        // 13. Cu + H₂SO₃ + O₂ → CuSO₃ + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "Cu",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Cu", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂SO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "S", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "O₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CuSO₃",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Cu", count = 1 },
                new AtomCount { atom = "S", count = 1 },
                new AtomCount { atom = "O", count = 3 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Avanzada"
        });

        // 14. MnO + HCl → MnCl + Cl + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "MnO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Mn", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "HCl",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 1 },
                new AtomCount { atom = "Cl", count = 1 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "MnCl",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Mn", count = 1 },
                new AtomCount { atom = "Cl", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "Cl",
            composition = new List<AtomCount> {
                new AtomCount { atom = "Cl", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Avanzada"
        });

        // 15. C + HNO₂ → CO₂ + NO + H₂O
        allReactions.Add(new SerializableChemicalEquation
        {
            reactants = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "C",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "HNO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 1 },
                new AtomCount { atom = "N", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        })
    },
            products = new List<SerializableCompound>
    {
        ProcessCompound(new SerializableCompound {
            formula = "CO₂",
            composition = new List<AtomCount> {
                new AtomCount { atom = "C", count = 1 },
                new AtomCount { atom = "O", count = 2 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "NO",
            composition = new List<AtomCount> {
                new AtomCount { atom = "N", count = 1 },
                new AtomCount { atom = "O", count = 1 }
            }
        }),
        ProcessCompound(new SerializableCompound {
            formula = "H₂O",
            composition = new List<AtomCount> {
                new AtomCount { atom = "H", count = 2 },
                new AtomCount { atom = "O", count = 1 }
            }
        })
    },
            reactionType = "desplazamiento",
            difficulty = "Avanzada"
        });
    }
 
    // Método para convertir subíndices al formato TextMeshPro con NEGRITA
    private string ConvertToTMPSubscripts(string formula)
    {
        Dictionary<char, string> subscriptMap = new Dictionary<char, string>
    {
        {'₀', "<b><sub>0</sub></b>"}, {'₁', "<b><sub>1</sub></b>"},
        {'₂', "<b><sub>2</sub></b>"}, {'₃', "<b><sub>3</sub></b>"},
        {'₄', "<b><sub>4</sub></b>"}, {'₅', "<b><sub>5</sub></b>"},
        {'₆', "<b><sub>6</sub></b>"}, {'₇', "<b><sub>7</sub></b>"},
        {'₈', "<b><sub>8</sub></b>"}, {'₉', "<b><sub>9</sub></b>"}
       
    };

        string result = "";
        foreach (char c in formula)
        {
            if (subscriptMap.ContainsKey(c))
                result += subscriptMap[c];
            else
                result += c; // Los paréntesis caerán aquí y se mantendrán normales
        }
        return result;
    }

    // Método para procesar TODAS las fórmulas de un compuesto
    private SerializableCompound ProcessCompound(SerializableCompound compound)
    {
        compound.formula = ConvertToTMPSubscripts(compound.formula);
        return compound;
    }
    public SerializableChemicalEquation GetRandomEquation()
    {
        if (allReactions.Count == 0) InitializeDefaultReactions();
        return allReactions[Random.Range(0, allReactions.Count)];
    }
}