using Api.Models;
using DTO;

namespace OptimizerTests
{
    [TestFixture]
    public class Tests
    {
        [Test]
        public void Test_Default()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),                    
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M1", "M2" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R2",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M1", "M2" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement };            

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, new List<QualificationDTO>());

            Assert.That(result[firstRequirement].PreselectedMembers.Count, Is.EqualTo(1));
            Assert.That(result[secondRequirement].PreselectedMembers.Count, Is.EqualTo(1));
            CollectionAssert.AreNotEquivalent(result[firstRequirement].PreselectedMembers, result[secondRequirement].PreselectedMembers);
        }

        [Test]
        public void Test_TrivialCaseInfluences()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 4,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M1", "M2", "M3", "M4", "M5" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R2",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M3" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, new List<QualificationDTO>());

            Assert.That(result[firstRequirement].PreselectedMembers.Union(result[secondRequirement].PreselectedMembers).Count(), Is.EqualTo(5));
        }

        [Test]
        public void Test_LockedCaseInfluences()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 4,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M1", "M2", "M3", "M4", "M5" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R2",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string> { "M3" },
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string>(),
                RequiredQualifications = new Dictionary<string, int>()
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, new List<QualificationDTO>());

            Assert.That(result[firstRequirement].PreselectedMembers.Count, Is.EqualTo(4));
            CollectionAssert.DoesNotContain(result[firstRequirement].PreselectedMembers, 3);
        }

        [Test]
        public void Test_LockedHelpersAreFilledTrivial()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var requirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 6,
                LockedMembers = new List<string> { "M1", "M2" },
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M3", "M4", "M5" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var requirements = new List<RequirementDTO> { requirement };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, new List<QualificationDTO>());

            CollectionAssert.AreEquivalent(new List<string>() { "M3", "M4", "M5" }, result[requirement].PreselectedMembers);
        }

        [Test]
        public void Test_LockedHelpersAreFilledOptimized()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var requirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 4,
                LockedMembers = new List<string> { "M1", "M2" },
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M3", "M4", "M5" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var requirements = new List<RequirementDTO> { requirement };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, new List<QualificationDTO>());

            Assert.That(result[requirement].PreselectedMembers.Count, Is.EqualTo(2));
        }

        [Test]
        public void Test_AvoidChangesForEqualOptimizations()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string> { "M1" },
                AvailableMembers = new List<string> { "M2" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R2",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string> { "M2" },
                AvailableMembers = new List<string> { "M1" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, new List<QualificationDTO>());

            Assert.That(result[firstRequirement].PreselectedMembers.First(), Is.EqualTo("M1"));
            Assert.That(result[secondRequirement].PreselectedMembers.First(), Is.EqualTo("M2"));
        }

        [Test]
        public void Test_InsertsIntoLockedAfterLockingTime()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(1),
                },
                new Event
                {
                    Id = "E2",
                    Date = now.AddDays(1),
                },
                new Event
                {
                    Id = "E3",
                    Date = now.AddDays(1),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now,
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M1" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E2",
                RoleId = "R2",
                LockingTime = now,
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string> { "M1" },
                AvailableMembers = new List<string>(),
                RequiredQualifications = new Dictionary<string, int>()
            };
            var thirdRequirement = new RequirementDTO
            {
                EventId = "E3",
                RoleId = "R3",
                LockingTime = now,
                RequiredAmount = 2,
                LockedMembers = new List<string> { "M2" },
                PreselectedMembers = new List<string> { "M1" },
                AvailableMembers = new List<string>(),
                RequiredQualifications = new Dictionary<string, int>()
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement, thirdRequirement };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, new List<QualificationDTO>());

            CollectionAssert.AreEquivalent(new List<string> { "M1" }, result[firstRequirement].LockedMembers);
            CollectionAssert.AreEquivalent(new List<string> { "M1" }, result[secondRequirement].LockedMembers);
            CollectionAssert.AreEquivalent(new List<string> { "M1", "M2" }, result[thirdRequirement].LockedMembers);
        }

        [Test]
        public void Test_SkipPastEvents()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(-1),
                },
                new Event
                {
                    Id = "E2",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(-2),
                RequiredAmount = 1,
                LockedMembers = new List<string> { "M1" },
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string>(),
                RequiredQualifications = new Dictionary<string, int>()
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E2",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string> { "M1" },
                AvailableMembers = new List<string> { "M2" },
                RequiredQualifications = new Dictionary<string, int>()
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, new List<QualificationDTO>());

            Assert.That(result.ContainsKey(firstRequirement), Is.False);

            CollectionAssert.IsEmpty(result[secondRequirement].LockedMembers);
            CollectionAssert.AreEquivalent(new List<string> { "M2" }, result[secondRequirement].PreselectedMembers);
            CollectionAssert.AreEquivalent(new List<string> { "M1" }, result[secondRequirement].AvailableMembers);
        }

        [Test]
        public void Test_OverfilledLockedHelpersUnchanged()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string> { "M1", "M2" },
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string>(),
                RequiredQualifications = new Dictionary<string, int>()
            };
            var requirements = new List<RequirementDTO> { firstRequirement };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, new List<QualificationDTO>());

            CollectionAssert.AreEquivalent(new List<string> { "M1", "M2" }, result[firstRequirement].LockedMembers);
            CollectionAssert.IsEmpty(result[firstRequirement].PreselectedMembers);
            CollectionAssert.IsEmpty(result[firstRequirement].AvailableMembers);
        }

        [Test]
        public void Test_QualificationRequired()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M1", "M2" },
                RequiredQualifications = new Dictionary<string, int> { { "Q1", 1 } }
            };
            var requirements = new List<RequirementDTO> { firstRequirement };
            var qualifications = new List<QualificationDTO>
            {
                new QualificationDTO
                {
                    Id = "Q1",
                    RoleId = "R1",
                    MemberIds = new List<string> { "M1" }
                }
            };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, qualifications);

            CollectionAssert.AreEquivalent(new List<string> { "M1" }, result[firstRequirement].PreselectedMembers);
        }

        [Test]
        public void Test_QualificationInfluences()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                },
                new Event
                {
                    Id = "E2",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>();
            var groups = new List<GroupDTO>();

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string> { "M2" },
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string>(),
                RequiredQualifications = new Dictionary<string, int> { { "Q1", 1 } }
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E2",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M1", "M2" },
                RequiredQualifications = new Dictionary<string, int> { { "Q1", 1 } }
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement };
            var qualifications = new List<QualificationDTO>
            {
                new QualificationDTO
                {
                    Id = "Q1",
                    RoleId = "R1",
                    MemberIds = new List<string> { "M2" }
                }
            };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, qualifications);

            CollectionAssert.AreEquivalent(new List<string> { "M2" }, result[secondRequirement].PreselectedMembers);
        }

        [Test]
        public void Test_FillMembers()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>
            {
                new RoleDTO
                {
                    Id = "R1",
                    MemberIds = new List<string> { "M1" }
                }
            };
            var groups = new List<GroupDTO>()
            {
                new GroupDTO
                {
                    Id = "G1",
                    MemberIds = new List<string> { "M1" }
                }
            };

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string> { },
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string>(),
                RequiredQualifications = new Dictionary<string, int> { },
                RequiredGroups = new List<string> { "G1" }
            };
            var requirements = new List<RequirementDTO> { firstRequirement };
            var qualifications = new List<QualificationDTO> { };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, qualifications);

            CollectionAssert.AreEquivalent(new List<string> { "M1" }, result[firstRequirement].FillMembers);
        }

        [Test]
        public void Test_FillMembersConsiderFixedMembers()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                },
                new Event
                {
                    Id = "E2",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>
            {
                new RoleDTO
                {
                    Id = "R1",
                    MemberIds = new List<string> { "M1", "M2" }
                }
            };
            var groups = new List<GroupDTO>()
            {
                new GroupDTO
                {
                    Id = "G1",
                    MemberIds = new List<string> { "M1", "M2" }
                }
            };

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string> { "M1" },
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string>(),
                RequiredQualifications = new Dictionary<string, int> { }
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E2",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { },
                RequiredQualifications = new Dictionary<string, int> { },
                RequiredGroups = new List<string> { "G1" }
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement };
            var qualifications = new List<QualificationDTO> { };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, qualifications);

            CollectionAssert.AreEquivalent(new List<string> { "M2" }, result[secondRequirement].FillMembers);
        }

        [Test]
        public void Test_FillMembersConsiderAvaialbleMembers()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                },
                new Event
                {
                    Id = "E2",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>
            {
                new RoleDTO
                {
                    Id = "R1",
                    MemberIds = new List<string> { "M1", "M2" }
                }
            };
            var groups = new List<GroupDTO>()
            {
                new GroupDTO
                {
                    Id = "G1",
                    MemberIds = new List<string> { "M1", "M2" }
                }
            };

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { "M1" },
                RequiredQualifications = new Dictionary<string, int> { }
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E2",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { },
                RequiredQualifications = new Dictionary<string, int> { },
                RequiredGroups = new List<string> { "G1" }
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement };
            var qualifications = new List<QualificationDTO> { };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, qualifications);

            CollectionAssert.AreEquivalent(new List<string> { "M2" }, result[secondRequirement].FillMembers);
        }

        [Test]
        public void Test_FillMembersEvenly()
        {
            var now = DateTime.UtcNow;
            var events = new List<Event>
            {
                new Event
                {
                    Id = "E1",
                    Date = now.AddDays(2),
                },
                new Event
                {
                    Id = "E2",
                    Date = now.AddDays(2),
                }
            };

            var roles = new List<RoleDTO>
            {
                new RoleDTO
                {
                    Id = "R1",
                    MemberIds = new List<string> { "M1", "M2" }
                }
            };
            var groups = new List<GroupDTO>()
            {
                new GroupDTO
                {
                    Id = "G1",
                    MemberIds = new List<string> { "M1", "M2" }
                }
            };

            var firstRequirement = new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string>(),
                RequiredQualifications = new Dictionary<string, int> { },
                RequiredGroups = new List<string> { "G1" }
            };
            var secondRequirement = new RequirementDTO
            {
                EventId = "E2",
                RoleId = "R1",
                LockingTime = now.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = new List<string> { },
                RequiredQualifications = new Dictionary<string, int> { },
                RequiredGroups = new List<string> { "G1" }
            };
            var requirements = new List<RequirementDTO> { firstRequirement, secondRequirement };
            var qualifications = new List<QualificationDTO> { };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, groups, qualifications);

            CollectionAssert.AreNotEqual(result[firstRequirement].FillMembers, result[secondRequirement].FillMembers);
        }

        //[Test]
        //public void Test_FillMembersToLockedMembers()
        //{
        //    var now = DateTime.UtcNow;
        //    var events = new List<Event>
        //    {
        //        new Event
        //        {
        //            Id = "E1",
        //            Date = now.AddDays(2),
        //        }
        //    };

        //    var roles = new List<RoleDTO>
        //    {
        //        new RoleDTO
        //        {
        //            Id = "R1",
        //            MemberIds = new List<string> { "M1", "M2" }
        //        }
        //    };

        //    var firstRequirement = new HelperDTO
        //    {
        //        Id = "1",
        //        EventId = "E1",
        //        RoleId = "R1",
        //        LockingTime = now,
        //        RequiredAmount = 2,
        //        LockedMembers = new List<string> {  },
        //        PreselectedMembers = new List<string>(),
        //        AvailableMembers = new List<string>(),
        //        RequiredQualifications = new Dictionary<string, int> { }
        //    };
        //    var requirements = new List<HelperDTO> { firstRequirement };
        //    var qualifications = new List<QualificationDTO> { };

        //    var result = Optimizer.Optimizer.OptimizeAssignments(events, requirements, roles, qualifications);

        //    CollectionAssert.AreEquivalent(new List<string> { "M1", "M2" }, result[firstRequirement].LockedMembers);
        //}

        private static RequirementDTO CreateSimpleRequirement(string roleId, List<string> availableMembers)
        {
            return new RequirementDTO
            {
                EventId = "E1",
                RoleId = roleId,
                LockingTime = DateTime.UtcNow.AddDays(1),
                RequiredAmount = 1,
                LockedMembers = new List<string>(),
                PreselectedMembers = new List<string>(),
                AvailableMembers = availableMembers,
                RequiredQualifications = new Dictionary<string, int>(),
                RequiredGroups = new List<string>()
            };
        }

        [Test]
        public void Test_FillMembers_WithoutRecommendedGroups_AllRoleMembersAllowed()
        {
            var events = new List<Event> { new Event { Id = "E1", Date = DateTime.UtcNow.AddDays(2) } };
            var roles = new List<RoleDTO> { new RoleDTO { Id = "R1", MemberIds = new List<string> { "M1" } } };
            var requirement = CreateSimpleRequirement("R1", new List<string>());

            var result = Optimizer.Optimizer.OptimizeAssignments(events, [requirement], roles, new List<GroupDTO>(), new List<QualificationDTO>());

            CollectionAssert.AreEquivalent(new List<string> { "M1" }, result[requirement].FillMembers);
        }

        [Test]
        public void Test_FillMembers_NotRecommendedWhenSelectedForOtherRoleOfSameEvent()
        {
            var events = new List<Event> { new Event { Id = "E1", Date = DateTime.UtcNow.AddDays(2) } };
            var roles = new List<RoleDTO>
            {
                new RoleDTO { Id = "R1", MemberIds = new List<string> { "M1" } },
                new RoleDTO { Id = "R2", MemberIds = new List<string> { "M1" } }
            };
            var firstRequirement = CreateSimpleRequirement("R1", new List<string> { "M1" });
            var secondRequirement = CreateSimpleRequirement("R2", new List<string>());
            secondRequirement.RequiredGroups = new List<string> { "G1" };
            var groups = new List<GroupDTO> { new GroupDTO { Id = "G1", MemberIds = new List<string> { "M1" } } };

            var result = Optimizer.Optimizer.OptimizeAssignments(events, [firstRequirement, secondRequirement], roles, groups, new List<QualificationDTO>());

            CollectionAssert.AreEquivalent(new List<string> { "M1" }, result[firstRequirement].PreselectedMembers);
            Assert.That(result[secondRequirement].FillMembers, Is.Empty);
        }

        private static RequirementDTO CreateQualificationRequirement(int requiredAmount, List<string> lockedMembers, List<string> availableMembers)
        {
            return new RequirementDTO
            {
                EventId = "E1",
                RoleId = "R1",
                LockingTime = DateTime.UtcNow.AddDays(1),
                RequiredAmount = requiredAmount,
                LockedMembers = lockedMembers,
                PreselectedMembers = new List<string>(),
                AvailableMembers = availableMembers,
                RequiredQualifications = new Dictionary<string, int> { { "Q1", 1 } }
            };
        }

        private static Dictionary<RequirementDTO, Optimizer.Optimizer.OptimizedAssignments> OptimizeSingleRequirement(RequirementDTO requirement, List<string> qualifiedMembers)
        {
            var events = new List<Event> { new Event { Id = "E1", Date = DateTime.UtcNow.AddDays(2) } };
            var qualifications = new List<QualificationDTO> { new QualificationDTO { Id = "Q1", RoleId = "R1", MemberIds = qualifiedMembers } };
            return Optimizer.Optimizer.OptimizeAssignments(events, [requirement], new List<RoleDTO>(), new List<GroupDTO>(), qualifications);
        }

        [Test]
        public void Test_Qualification_RequirementAlreadyFilledByLockedMembers_NoOverfill()
        {
            var requirement = CreateQualificationRequirement(2, ["M1", "M2"], ["M3"]);

            var result = OptimizeSingleRequirement(requirement, ["M1", "M3"]);

            Assert.That(result[requirement].PreselectedMembers, Is.Empty);
        }

        [Test]
        public void Test_Qualification_LockedMemberWithoutQualificationFillsRequirement_NoOverfill()
        {
            var requirement = CreateQualificationRequirement(1, ["M1"], ["M2"]);

            var result = OptimizeSingleRequirement(requirement, ["M2"]);

            Assert.That(result[requirement].PreselectedMembers, Is.Empty);
        }

        [Test]
        public void Test_Qualification_CoveredByLockedMember_FreeSlotStillFilled()
        {
            var requirement = CreateQualificationRequirement(2, ["M1"], ["M2"]);

            var result = OptimizeSingleRequirement(requirement, ["M1"]);

            CollectionAssert.AreEquivalent(new List<string> { "M2" }, result[requirement].PreselectedMembers);
        }
    }
}