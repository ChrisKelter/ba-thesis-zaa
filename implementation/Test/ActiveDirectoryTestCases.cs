using System;
using System.Collections.Generic;
using Management.Data.Model;

namespace Test.Manager
{
    public class ActiveDirectoryTestCases
    {
        public static readonly List<User> ImportSuccess = new()
        {
            new()
            {
                UserName = "not-existing-1",
                FirstName = "not 1",
                LastName = "Existing 1",
                Email = "not1@existing.com",
                CreateObjectDateTime = DateTime.Now,
                UpdateObjectDateTime = DateTime.Now,
                WindowsIdentity = "DOMAIN\\not1"
            },
            new()
            {
                UserName = "not-existing-2",
                FirstName = "not 2",
                LastName = "Existing 2",
                Email = "not2@existing.com",
                CreateObjectDateTime = DateTime.Now,
                UpdateObjectDateTime = DateTime.Now,
                WindowsIdentity = "DOMAIN\\not2"
            }
        };

        public static readonly List<User> ImportWithWindowsIdentityIsNull = new()
        {
            new()
            {
                UserName = "not-existing-1",
                FirstName = "not 1",
                LastName = "Existing 1",
                Email = "not1@existing.com",
                CreateObjectDateTime = DateTime.Now,
                UpdateObjectDateTime = DateTime.Now,
                WindowsIdentity = "DOMAIN\\not1"
            },
            new()
            {
                UserName = "not-existing-2",
                FirstName = "not 2",
                LastName = "Existing 2",
                Email = "not2@existing.com",
                CreateObjectDateTime = DateTime.Now,
                UpdateObjectDateTime = DateTime.Now
            }
        };

        public static readonly List<User> ImportWithExistingUsername = new()
        {
            new()
            {
                UserName = "not-existing-1",
                FirstName = "not 1",
                LastName = "Existing 1",
                Email = "not1@existing.com",
                CreateObjectDateTime = DateTime.Now,
                UpdateObjectDateTime = DateTime.Now,
                WindowsIdentity = "DOMAIN\\not1"
            },
            new()
            {
                UserName = "admin",
                FirstName = "not 2",
                LastName = "Existing 2",
                Email = "not2@existing.com",
                CreateObjectDateTime = DateTime.Now,
                UpdateObjectDateTime = DateTime.Now,
                WindowsIdentity = "DOMAIN\\not2"
            }
        };

        public static readonly List<User> ImportWithExistingWindowsIdentity = new()
        {
            new()
            {
                UserName = "not-existing-1",
                FirstName = "not 1",
                LastName = "Existing 1",
                Email = "not1@existing.com",
                CreateObjectDateTime = DateTime.Now,
                UpdateObjectDateTime = DateTime.Now,
                WindowsIdentity = "DOMAIN\\WindowsIdentity"
            },
            new()
            {
                UserName = "not-existing-2",
                FirstName = "not 2",
                LastName = "Existing 2",
                Email = "not2@existing.com",
                CreateObjectDateTime = DateTime.Now,
                UpdateObjectDateTime = DateTime.Now,
                WindowsIdentity = "DOMAIN\\not2"
            }
        };
    }
}