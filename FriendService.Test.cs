using SocialNetwork;
using SocialNetwork.BLL.Services;
using SocialNetwork.BLL.Exceptions;
using System;
using SocialNetwork.BLL.Models;
using SocialNetwork.DAL.Entities;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace SocialNetwork.Tests
{
    [TestFixture]
    public class Tests
    {
        FriendService friendService = new FriendService();
        FriendData friendData = new FriendData();

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void AddFriend_MustReturnArgumentNullException()
        {
            friendData.FriendEmail = "";
            Assert.Throws<ArgumentNullException> (() => friendService.AddFriend(friendData));
        }

        [Test]
        public void AddFriend_MustReturnArgumentException()
        {
            friendData.FriendEmail = "1@";
            Assert.Throws<ArgumentException>(() => friendService.AddFriend(friendData));
        }

        [Test]
        public void RemoveFriend_ReturnUserNotFoundException()
        {
            string friendEmail = "";
            Assert.Throws<ArgumentNullException>(() => friendService.RemoveFriend(friendEmail));
        }

        [Test]
        public void RemoveFriend_ReturnArgumentException()
        {
            string friendEmail = "1@";
            Assert.Throws<ArgumentException>(() => friendService.RemoveFriend(friendEmail));
        }
        
    }
}